using ClientReport.Entities;
using CsvHelper;
using CsvHelper.Configuration;
using HotChocolate.Language;
using HotChocolate.Resolvers;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Configuration;
using System.Formats.Asn1;
using System.Globalization;
using System.Reflection;
using System.Text;



namespace ClientReport
{
    public class ClientReportService : IClientReportService
    {
        private readonly AppDbContext _context;

        public ClientReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UploadReports> UploadReportAsync(IFormFile file, string scoUserId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file.");

            var freshRecords = new List<ClientDetails>();
            string effectiveScoUserId = scoUserId;
            DateTime reportDateParsed = DateTime.UtcNow;

            var extension = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension == ".xlsx")
            {
                using var stream = file.OpenReadStream();
                using var package = new ExcelPackage(stream);

                var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                    ?? throw new Exception("No worksheet found.");

                if (worksheet.Dimension == null)
                    throw new Exception("Worksheet is empty.");

                string? scoUserIdFromSheet = GetTextRightOfLabel(worksheet, "CCO USER ID");
                effectiveScoUserId = string.IsNullOrWhiteSpace(scoUserIdFromSheet)
                   ? scoUserId
                   : scoUserIdFromSheet;

                reportDateParsed = DateTime.UtcNow;
                {
                    object? dateRaw = GetRawRightOfLabel(worksheet, "Date");
                    string? dateText = GetTextRightOfLabel(worksheet, "Date");
                    if (dateRaw is double oa) reportDateParsed = DateTime.FromOADate(oa);
                    else if (DateTime.TryParse(dateText, out var parsed)) reportDateParsed = parsed;
                }

                int endRow = worksheet.Dimension.End.Row;
                int endCol = worksheet.Dimension.End.Column;
                int headerRow = FindHeaderRow(worksheet, endRow);
                if (headerRow == -1)
                    throw new Exception("Unable to find header row.");

                var headers = new Dictionary<int, string>();
                for (int col = 1; col <= endCol; col++)
                {
                    var text = worksheet.Cells[headerRow, col].Text?.Trim();
                    if (!string.IsNullOrWhiteSpace(text)) headers[col] = text;
                }
                //to store the normalized data and the actual value
                var props = typeof(ClientDetails)
                    .GetProperties()
                    .ToDictionary(p => Normalize(p.Name), p => p);

                for (int row = headerRow + 1; row <= endRow; row++)
                {
                    var record = new ClientDetails();
                    bool populated = false;

                    foreach (var kv in headers)
                    {
                        int col = kv.Key;
                        string header = kv.Value;
                        string normalized = Normalize(header);

                        if (!props.TryGetValue(normalized, out PropertyInfo prop))
                            continue;

                        var cell = worksheet.Cells[row, col];
                        string text = cell.Text?.Trim();
                        object raw = cell.Value;

                        object value = ConvertCellValue(prop.PropertyType, raw, text);
                        if (value != null)
                        {
                            prop.SetValue(record, value);
                            populated = true;
                        }
                    }

                    if (populated) freshRecords.Add(record);
                }
            }
            else if (extension == ".csv")
            {
                // BOM-aware reader
                using var reader = new StreamReader(
                    file.OpenReadStream(),
                    new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                    detectEncodingFromByteOrderMarks: true);

                // Use CsvHelper to reliably parse commas inside quotes
                var config = new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = false,      // we'll find the real header ourselves
                    Delimiter = ",",
                    DetectColumnCountChanges = false,
                    BadDataFound = null,
                    MissingFieldFound = null,
                    HeaderValidated = null,
                };

                using var csv = new CsvReader(reader, config);

                string[]? headerRow = null;

                Dictionary<int, PropertyInfo> columnToProperty = new();

                var propByNormalized = typeof(ClientDetails)
                    .GetProperties()
                    .ToDictionary(p => Normalize(p.Name), p => p);

                while (csv.Read())
                {
                    var row = csv.Parser.Record ?? Array.Empty<string>();
                    if (row.Length == 0) continue;
                    // var ssid = Normalize(row[0]);

                    if (LabelEquals(row[0], "CCO USER ID"))
                    {
                        effectiveScoUserId = row[1]?.Trim();
                        continue;
                    }

                    var norm = row.Select(Normalize).ToArray();

                    bool looksLikeHeader =
                        norm.Contains("productoffername") &&
                        norm.Contains("subscriptionidcontractnumber") &&
                        norm.Contains("status");

                    if (looksLikeHeader)
                    {
                        headerRow = row;
                        break;
                    }
                }

                if (headerRow == null)
                    throw new InvalidDataException("Could not find the table header row in the CSV.");

                // 2) Build a column → property map based on normalized names
                for (int i = 0; i < headerRow.Length; i++)
                {
                    var h = headerRow[i] ?? string.Empty;
                    var normalized = Normalize(h);
                    if (propByNormalized.TryGetValue(normalized, out var prop))
                    {
                        columnToProperty[i] = prop;
                    }
                }

                // 3) Read the data rows
                while (csv.Read())
                {
                    var row = csv.Parser.Record ?? Array.Empty<string>();
                    if (row.Length == 0) continue;

                    var record = new ClientDetails();
                    bool populated = false;

                    foreach (var kv in columnToProperty)
                    {
                        int colIndex = kv.Key;
                        var prop = kv.Value;

                        string text = colIndex < row.Length ? row[colIndex]?.Trim() : null;

                        object value = ConvertCellValue(prop.PropertyType, rawValue: null, text: text);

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

                reportDateParsed = DateTime.UtcNow;
            }
            else
            {
                throw new NotSupportedException("Only .xlsx and .csv files are supported.");
            }

            await using var tx = await _context.Database.BeginTransactionAsync();
            var existing = await _context.UploadReports
                  .Include(r => r.ClientDetails)
                  .SingleOrDefaultAsync(r => r.ScoUserId == effectiveScoUserId);
            if (existing == null)
            {
                var newParent = new UploadReports
                {
                    ScoUserId = effectiveScoUserId,
                    ReportDate = reportDateParsed,
                    FileName = file.FileName,   // <- use FileName instead of Name
                    ClientDetails = freshRecords
                };

                //foreach (var rec in freshRecords)
                //{
                //    newParent.Records.Add(rec);
                //}

                _context.UploadReports.Add(newParent);
                await _context.SaveChangesAsync();

                //  await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return newParent;
            } else
            {
                if (existing.ClientDetails?.Count > 0)
                {
                    _context.ClientDetails.RemoveRange(existing.ClientDetails);
                    await _context.SaveChangesAsync();
                }

                existing.ClientDetails = freshRecords;
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return existing;

            }


        }
 






        public async Task<List<ClientDetails>> GetByScoUserIdAsync(string scoUserId)
        {
            return await _context.ClientDetails
                  .Where(x => x.UploadReport.ScoUserId == scoUserId)
                  .ToListAsync();
        }

        public async Task<ClientDetails> UpdateAsync(int id, ClientDetails input, List<string> providedFields)
        {
            var entity = await _context.ClientDetails.FindAsync(id);

            if (entity == null)
                throw new Exception("Client not found");

            foreach (var field in providedFields)
            {
                var property = typeof(ClientDetails).GetProperty(field);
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

        #region private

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
            if (string.IsNullOrWhiteSpace(text) && rawValue == null)
                return null;

            Type t = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (t == typeof(string))
                return text;

            if (t == typeof(int))
                return int.TryParse(text, out var i) ? i : null;

            if (t == typeof(decimal))
                return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : null;

            if (t == typeof(DateTime))
            {
                if (rawValue is double oa)
                    return DateTime.FromOADate(oa);

                if (DateTime.TryParse(text, out var dt))
                    return dt;

                return null;
            }

            return text;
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
        #endregion

    }


}