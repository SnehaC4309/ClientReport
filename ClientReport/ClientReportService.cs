using ClientReport.Models;
using HotChocolate.Language;
using HotChocolate.Resolvers;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Configuration;
using System.Globalization;
using System.Reflection;



namespace ClientReport
{
    public class ClientReportService : IClientReportService
    {
        private readonly AppDbContext _context;

        public ClientReportService(AppDbContext context)
        {
            _context = context;
        }



        public async Task<UploadReport> UploadReportAsync(IFile file, string scoUserId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file.");


            using var stream = file.OpenReadStream();
            using var package = new ExcelPackage(stream);

            var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                ?? throw new Exception("No worksheet found.");

            if (worksheet.Dimension == null)
                throw new Exception("Worksheet is empty.");

            string? scoUserIdFromSheet = GetTextRightOfLabel(worksheet, "CCO USER ID");
            string effectiveScoUserId = string.IsNullOrWhiteSpace(scoUserIdFromSheet)
                ? scoUserId
                : scoUserIdFromSheet;

            DateTime reportDateParsed = DateTime.UtcNow;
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

            var props = typeof(ClientDetails)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .ToDictionary(p => p.Name.ToLowerInvariant(), p => p);

            var freshRecords = new List<ClientDetails>();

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

            await using var tx = await _context.Database.BeginTransactionAsync();

            var existing = await _context.UploadReports
                .Include(r => r.Records)
                .SingleOrDefaultAsync(r => r.ScoUserId == effectiveScoUserId);

            if (existing == null)
            {
                var newParent = new UploadReport
                {
                    ScoUserId = effectiveScoUserId,
                    ReportDate = reportDateParsed,
                    FileName = file.Name,
                    Records = new List<ClientDetails>()
                };

                foreach (var rec in freshRecords)
                {
                    newParent.Records.Add(rec);
                }

                _context.UploadReports.Add(newParent);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return newParent;
            }
            else
            {

                if (existing.Records?.Count > 0)
                {
                    _context.ClientDetails.RemoveRange(existing.Records);
                    await _context.SaveChangesAsync();
                }

                foreach (var rec in freshRecords)
                {
                    existing.Records.Add(rec);
                }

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

    public async Task<ClientDetails> UpdateAsync(
        int id,
        ClientDetails input,
        ISet<string> providedFields,
        IDictionary<string, IValueNode> nodeMap)
        {
            var entity = await _context.ClientDetails.FindAsync(id);
            var entry = _context.Entry(entity);

            foreach (var prop in typeof(ClientDetails).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (string.Equals(prop.Name, nameof(ClientDetails.Id), StringComparison.OrdinalIgnoreCase)) continue;
                if (string.Equals(prop.Name, nameof(ClientDetails.UploadReportId), StringComparison.OrdinalIgnoreCase)) continue;
                if (string.Equals(prop.Name, nameof(ClientDetails.UploadReport), StringComparison.OrdinalIgnoreCase)) continue;

                if (!providedFields.Contains(prop.Name)) continue;


                var newValue = prop.GetValue(input);
                entry.Property(prop.Name).CurrentValue = newValue;
            }

            await _context.SaveChangesAsync();
            return entity;
        }




        public async Task<bool> DeleteByScoUserIdAsync(string scoUserId)
        {
            try
            {

                var reports = await _context.UploadReports
                    .Where(x => x.ScoUserId == scoUserId)
                    .FirstOrDefaultAsync();

                _context.UploadReports.RemoveRange(reports);
                var response = await _context.SaveChangesAsync();

                var Clientdetails = await _context.ClientDetails
                   .Where(x => x.UploadReportId == reports.Id)
                   .ToListAsync();

                _context.ClientDetails.RemoveRange(Clientdetails);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }



        private int FindHeaderRow(ExcelWorksheet ws, int maxRow)
        {
            var expectedHeaders = new[]
            {
                "Product", "Description", "Subscription", "Status", "Start", "End", "Renewal"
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

        private bool LabelEquals(string cellText, string expected)
        {
            string Normalize(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
            return Normalize(cellText) == Normalize(expected);
        }


    }

}