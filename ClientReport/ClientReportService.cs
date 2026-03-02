using AutoMapper;
using ClientReport.Dtos;
using ClientReport.Entities;
using CsvHelper;
using CsvHelper.Configuration;
using HotChocolate.Language;
using HotChocolate.Resolvers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.VisualBasic;
using OfficeOpenXml;
using OfficeOpenXml.Configuration;
using OfficeOpenXml.Style;
using System.Data;
using System.Data.Common;
using System.Formats.Asn1;
using System.Globalization;
using System.Reflection;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using EFCore.BulkExtensions;




namespace ClientReport
{
    public class ClientReportService : IClientReportService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ClientReportService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task<UploadReportResponseDto> UploadReportAsync(IFormFile file, string scoUserId)
        {
            LogTime("Upload started");

            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file.");

            var clientRecords = new List<ClientDetail>();
            string effectiveScoUserId = scoUserId;
            DateTime reportDate = DateTime.UtcNow;
            UploadReport response = new UploadReport();

            var extension = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension == ".xlsx")
            {
                LogTime("Reading Excel file started");

                (clientRecords, effectiveScoUserId, reportDate) = await ReadExcelFileAsync(file, scoUserId);
                LogTime("Reading Excel file completed");

            }
            else if (extension == ".csv")
            {
                LogTime("Reading csv file started");

                (clientRecords, effectiveScoUserId, reportDate) = await ReadCsvFileAsync(file, scoUserId);
                LogTime("Reading Excel file Completed");

            }
            else
            {
                throw new NotSupportedException("Only .xlsx and .csv files are supported.");
            }

            var existingReport = await _context.UploadReports
         .Where(r => r.ScoUserId == effectiveScoUserId)
         .OrderByDescending(r => r.ReportDate)
         .FirstOrDefaultAsync();

            if (existingReport == null)
            {
                LogTime("Inserting new report started");
                response = await InsertNewReportAsync(file.FileName, clientRecords, effectiveScoUserId, reportDate);
                LogTime("Inserting new report completed");
            }
            else
            {
                response = await UpdateExistingReportAsync(existingReport, clientRecords);
            }
            return new UploadReportResponseDto
            {
                Id = response.Id,
                ScoUserId = response.ScoUserId,
                ReportDate = response.ReportDate,
                FileName = response.FileName,
                clientDetailsDtos = _mapper.Map<List<ClientDetailsDto>>(clientRecords)
            };
        }

        public async Task<List<ClientDetail>> GetByScoUserIdAsync(string scoUserId)
        {
            return await _context.ClientDetails
                  .Where(x => x.UploadReport.ScoUserId == scoUserId)
                  .ToListAsync();
        }

        public async Task<ClientDetail> UpdateAsync(int id, ClientDetail input, List<string> providedFields)
        {
            var entity = await _context.ClientDetails.FindAsync(id);

            if (entity == null)
                throw new Exception("Client not found");

            foreach (var field in providedFields)
            {
                var property = typeof(ClientDetail).GetProperty(field);
                if (property == null)
                    continue;

                var newValue = property.GetValue(input);
                property.SetValue(entity, newValue);
            }

            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteByScoUserIdAsync(string scoUserId)
        {
            var report = await _context.UploadReports
                .FirstOrDefaultAsync(x => x.ScoUserId == scoUserId);

            if (report == null)
                return false;

            var clientdetails = await _context.ClientDetails
               .Where(x => x.UploadReportId == report.Id)
               .ToListAsync();

            _context.ClientDetails.RemoveRange(clientdetails);
            _context.UploadReports.Remove(report);
            await _context.SaveChangesAsync();
            return true;
        }



        #region private methods 


        private async Task<UploadReport> UpdateExistingReportAsync(UploadReport existingReport, List<ClientDetail> clientRecords)
        {


            try
            {
                await DeleteReportCompletelyAsync(existingReport.Id);

                await _context.ClientDetails
                    .Where(cd => cd.UploadReportId == existingReport.Id)
                    .ExecuteDeleteAsync();

                existingReport.UpdatedAt = DateTime.UtcNow;

                foreach (var rec in clientRecords)
                {

                    rec.CreatedAt = DateTime.UtcNow;
                    rec.UpdatedAt = null;
                    rec.UploadReportId = existingReport.Id;
                }

                await _context.BulkInsertAsync(clientRecords);

                await _context.SaveChangesAsync();

                await AddRelatedEntitiesAsync();


                _context.Database.SetCommandTimeout(null);

                return existingReport;
            }
            catch
            {
                _context.Database.SetCommandTimeout(null);
                throw;
            }
        }
        private async Task<UploadReport> InsertNewReportAsync(string fileName, List<ClientDetail> clientRecords, string scoUserId, DateTime reportDate)
        {
            var newReport = new UploadReport
            {
                ScoUserId = scoUserId,
                ReportDate = reportDate,
                FileName = fileName,
                CreatedAt = DateTime.UtcNow,

            };

            _context.UploadReports.Add(newReport);
            await _context.SaveChangesAsync();

            var now = DateTime.UtcNow;
            foreach (var rec in clientRecords)
            {
                rec.UploadReportId = newReport.Id;
                rec.CreatedAt = now;
                rec.UpdatedAt = null;
            }
            LogTime("Inserting Client Records");
            await _context.BulkInsertAsync(clientRecords);
            LogTime("Inserting Client Records Completed");

            await _context.SaveChangesAsync();

            await AddRelatedEntitiesAsync();

            return newReport;
        }

         

        private async Task AddRelatedEntitiesAsync()
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            var connection = _context.Database.GetDbConnection();
            var sqlTransaction = transaction.GetDbTransaction();

            try
            {
                await using var command = connection.CreateCommand();
                command.Transaction = sqlTransaction;

                if (connection.State != System.Data.ConnectionState.Open)
                    await connection.OpenAsync();

                // Call each SP once
                string[] sps = new string[]
                {
            "usp_InsertCustomer",
            "usp_InsertProduct",
            "usp_InsertCustomerOrders",
            "usp_InsertOrderItems",

            "usp_InsertSubscriptions",
            "usp_InsertContractBillTo",
            "usp_InsertProductShipTo",
            "usp_InsertProductBillTo",
            "usp_InsertFinancialDistributorBillTo",
            "usp_InsertWarranty"
                };
                LogTime("Executing related SPs started");

                foreach (var sp in sps)
                {
                    command.CommandText = sp;
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    await command.ExecuteNonQueryAsync();

                }
                LogTime("Executing related SPs Completed");


                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Failed to save client details via SPs.", ex);
            }
        }
      

        private async Task<(List<ClientDetail> clientDetails, string scoUserId, DateTime reportDate)> ReadExcelFileAsync(IFormFile excelFile, string defaultScoUserId)
        {
            var clientDetailsList = new List<ClientDetail>();
            string effectiveScoUserId = defaultScoUserId;
            DateTime reportDate = DateTime.UtcNow;

            using var stream = excelFile.OpenReadStream();
            using var package = new ExcelPackage(stream);

            var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                ?? throw new Exception("No worksheet found in the Excel file.");

            if (worksheet.Dimension == null)
                throw new Exception("The worksheet is empty.");

            // Read SCO/CCO USER ID from the sheet
            var scoUserFromSheet = GetTextRightOfLabel(worksheet, "CCO USER ID");
            if (!string.IsNullOrWhiteSpace(scoUserFromSheet))
                effectiveScoUserId = scoUserFromSheet.Trim();

            // Read Report Date
            object? rawDate = GetRawRightOfLabel(worksheet, "Date");
            string? textDate = GetTextRightOfLabel(worksheet, "Date");

            if (rawDate is double oaDate)
                reportDate = DateTime.FromOADate(oaDate);
            else if (DateTime.TryParse(textDate, out var parsedDate))
                reportDate = parsedDate;

            int totalRows = worksheet.Dimension.End.Row;
            int totalColumns = worksheet.Dimension.End.Column;

            int headerRowIndex = FindHeaderRow(worksheet, totalRows);
            if (headerRowIndex == -1)
                throw new Exception("Header row not found in the worksheet.");

            // Map property names to Excel columns
            var propertyMap = typeof(ClientDetail)
                .GetProperties()
                .ToDictionary(p => Normalize(p.Name), p => p);

            var columnToPropertyMap = new Dictionary<int, PropertyInfo>();

            for (int col = 1; col <= totalColumns; col++)
            {
                string headerText = worksheet.Cells[headerRowIndex, col].Text?.Trim() ?? "";
                string normalizedHeader = Normalize(headerText);

                if (propertyMap.TryGetValue(normalizedHeader, out var property))
                {
                    columnToPropertyMap[col] = property;
                }
            }

            // Read data rows
            for (int row = headerRowIndex + 1; row <= totalRows; row++)
            {
                var clientDetail = new ClientDetail();
                bool hasData = false;

                foreach (var kv in columnToPropertyMap)
                {
                    int colIndex = kv.Key;
                    var property = kv.Value;

                    var cell = worksheet.Cells[row, colIndex];

                    string cellText = cell.Text?.Trim();
                    object rawCellValue = cell.Value;

                    object? value = ConvertCellValue(property.PropertyType, rawCellValue, cellText);

                    if (value != null)
                    {
                        property.SetValue(clientDetail, value);
                        hasData = true;
                    }
                }

                if (hasData)
                    clientDetailsList.Add(clientDetail);
            }

            return (clientDetailsList, effectiveScoUserId, reportDate);
        }
        private async Task<(List<ClientDetail>, string, DateTime)> ReadCsvFileAsync(IFormFile file, string scoUserId)
        {
            var freshRecords = new List<ClientDetail>();
            string effectiveScoUserId = scoUserId;
            DateTime reportDateParsed = DateTime.UtcNow;

            // BOM-aware reader
            using var reader = new StreamReader(
                file.OpenReadStream(),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                detectEncodingFromByteOrderMarks: true);

            // CSV config
            var config = new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
                Delimiter = ",",
                BadDataFound = null,
                MissingFieldFound = null,
                HeaderValidated = null,
                DetectColumnCountChanges = false
            };

            using var csv = new CsvReader(reader, config);

            string[]? headerRow = null;
            Dictionary<int, PropertyInfo> columnToProperty = new();

            var propByNormalized = typeof(ClientDetail)
                .GetProperties()
                .ToDictionary(p => Normalize(p.Name), p => p);

            while (csv.Read())
            {
                var row = csv.Parser.Record?.Select(r => r?.Trim()).ToArray() ?? Array.Empty<string>();
                if (row.Length == 0) continue;

                // Metadata rows
                if (LabelEquals(row[0], "CCO USER ID"))
                {
                    effectiveScoUserId = row.Length > 1 ? row[1]?.Trim() ?? scoUserId : scoUserId;
                    continue;
                }

                if (LabelEquals(row[0], "Date"))
                {
                    if (row.Length > 1 && DateTime.TryParse(row[1]?.Trim(), out var parsedDate))
                    {
                        reportDateParsed = parsedDate;
                    }
                    continue;
                }

                var normalizedRow = row.Select(Normalize).ToArray();
                bool looksLikeHeader =
                    normalizedRow.Contains("productoffername") &&
                    normalizedRow.Contains("subscriptionidcontractnumber") &&
                    normalizedRow.Contains("status");

                if (looksLikeHeader)
                {
                    headerRow = row;

                    for (int i = 0; i < headerRow.Length; i++)
                    {
                        var normalized = Normalize(headerRow[i]);
                        if (propByNormalized.TryGetValue(normalized, out var prop))
                        {
                            columnToProperty[i] = prop;
                        }
                    }
                    break; 
                }
            }

            if (headerRow == null)
                throw new InvalidDataException("Could not find the table header row in the CSV.");

            while (csv.Read())
            {
                var row = csv.Parser.Record?.Select(r => r?.Trim()).ToArray() ?? Array.Empty<string>();
                if (row.Length == 0) continue;

                var record = new ClientDetail();
                bool populated = false;

                foreach (var kv in columnToProperty)
                {
                    int colIndex = kv.Key;
                    var prop = kv.Value;

                    string? text = colIndex < row.Length ? row[colIndex]?.Trim() : null;

                    object? value = ConvertCellValue(prop.PropertyType, rawValue: null, text: text);

                    if (value != null)
                    {
                        prop.SetValue(record, value);
                        populated = true;
                    }
                }

                if (populated)
                    freshRecords.Add(record);
            }

            if (string.IsNullOrWhiteSpace(effectiveScoUserId))
                effectiveScoUserId = scoUserId;

            return (freshRecords, effectiveScoUserId, reportDateParsed);
        }
        private async Task DeleteReportCompletelyAsync(int reportId)
        {
            _context.Database.SetCommandTimeout(180);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.OrderItems.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.Warranties.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.ProductBillTos.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.FinancialDistributorBillTos.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.ProductShipTos.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.ContractBillTos.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.Subscriptions.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.CustomerOrders.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.Products.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
                await _context.Customers.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();

                await _context.ClientDetails.Where(cd => cd.UploadReportId == reportId).ExecuteDeleteAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            finally
            {
                _context.Database.SetCommandTimeout(null);
            }
        }

        private static int? TryParseInt(string? s)
        {
            if (int.TryParse(s, out var i)) return i;
            return null;
        }



        private int FindHeaderRow(ExcelWorksheet ws, int maxRow)
        {
            var expectedHeaders = new[]
            {
                "Product", "Description", "Subscription", "Status", "Start Date", "End Date", "Renewal"
            };

            for (int row = 1; row <= maxRow; row++)
            {
                int matches = 0;
                for (int col = 1; col <= ws.Dimension.End.Column; col++)
                {
                    var text = ws.Cells[row, col].Text?.Trim();
                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    if (expectedHeaders.Any(e => text.Contains(e, StringComparison.OrdinalIgnoreCase)))
                        matches++;
                }

                if (matches >= 3)
                    return row;
            }

            return -1;
        }


        private string Normalize(string header)
        {
            if (header == null) return string.Empty;
            return string.Concat(header
                .Where(char.IsLetterOrDigit))
                .ToLower();
        }

        private object ConvertCellValue(Type targetType, object rawValue, string text)
        {
            Type t = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (rawValue == null && string.IsNullOrWhiteSpace(text))
                return null;
            if (string.IsNullOrWhiteSpace(text))
                return null;
            if (t == typeof(int) || t == typeof(decimal) || t == typeof(double) || t == typeof(long))
            {
                if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var num))
                {
                    return Convert.ChangeType(num, t);
                }


                if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    double oaDate = dt.ToOADate();
                    return Convert.ChangeType(oaDate, t);
                }

                return t.IsValueType ? Activator.CreateInstance(t) : null;
            }

            if (t == typeof(DateTime))
            {
                //string[] formats = { "MM/dd/yyyy", "dd/MM/yyyy", "yyyy-MM-dd" }; // add any expected formats

                //if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dt))
                //    return dt;

                string[] formats = { "MM/dd/yyyy", "dd/MM/yyyy", "yyyy-MM-dd" }; // add any expected formats
                if (DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                {
                    return dt;
                }
                if (rawValue is double d)
                    return DateTime.FromOADate(d);

                if (double.TryParse(text, out double dText))
                    return DateTime.FromOADate(dText);

                return null;
            }

            if (t == typeof(string))
            {
                if (rawValue != null)
                    return rawValue.ToString().Trim();

                return text?.Trim();
            }

          

            if (t == typeof(decimal))
                return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : null;


            if (t == typeof(DateTime))
            {
                if (rawValue is double d)
                    return DateTime.FromOADate(d);

                if (DateTime.TryParse(text, out var dt))
                    return dt;

                return null;
            }

            if (t == typeof(bool))
            {
                if (bool.TryParse(text, out var b))
                    return b;

                return text == "1" || text?.ToLower() == "yes";
            }


            return rawValue ?? text;
        }
        private string? GetTextRightOfLabel(ExcelWorksheet ws, string label, int maxRows = 20, int maxCols = 5)
        {
            for (int row = 1; row <= Math.Min(ws.Dimension.End.Row, maxRows); row++)
            {
                for (int col = 1; col <= Math.Min(ws.Dimension.End.Column, maxCols); col++)
                {
                    string text = ws.Cells[row, col].Text?.Trim();

                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    if (LabelEquals(text, label))
                    {
                        int rightCol = col + 1;
                        if (rightCol <= ws.Dimension.End.Column)
                            return ws.Cells[row, rightCol].Text?.Trim();
                    }
                }
            }
            return null;
        }

        private object? GetRawRightOfLabel(ExcelWorksheet ws, string label, int maxRows = 20, int maxCols = 5)
        {
            for (int row = 1; row <= Math.Min(ws.Dimension.End.Row, maxRows); row++)
            {
                for (int col = 1; col <= Math.Min(ws.Dimension.End.Column, maxCols); col++)
                {
                    string text = ws.Cells[row, col].Text?.Trim();

                    if (!LabelEquals(text, label))
                        continue;

                    int rightCol = col + 1;
                    if (rightCol <= ws.Dimension.End.Column)
                        return ws.Cells[row, rightCol].Value;
                }
            }
            return null;
        }

        private bool LabelEquals(string? cellText, string expected)
        {
            string NormalizeLocal(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(cellText)) return false;
            return NormalizeLocal(cellText) == NormalizeLocal(expected);
        }

        private void LogTime(string milestone)
        {
            var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fff");
            Console.WriteLine($"[{timestamp}] - {milestone}");
        }

        #endregion
    }


}