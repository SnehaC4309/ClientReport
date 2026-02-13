using ClientReport.Models;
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

        public async Task<UploadReport> UploadReportAsync(Stream content, string fileName, string contentType, string scoUserId)
        {
            if (content == null || content.Length == 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.License.SetNonCommercialPersonal("YourName");

            using var stream = new MemoryStream();
            await content.CopyToAsync(stream);
            stream.Position = 0;


            using var package = new ExcelPackage(content);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                ?? throw new Exception("No worksheet found.");

            if (worksheet.Dimension == null)
                throw new Exception("Worksheet is empty.");




            string? titleFromSheet = worksheet.Cells[1, 1].Text?.Trim();
            if (string.IsNullOrWhiteSpace(titleFromSheet))
            {
                // Fallback: locate first non-empty cell in row 1
                for (int c = 1; c <= 10; c++)
                {
                    string t = worksheet.Cells[1, c].Text?.Trim();
                    if (!string.IsNullOrWhiteSpace(t))
                    {
                        titleFromSheet = t;
                        break;
                    }
                }
            }

            string? scoUserIdFromSheet = GetTextRightOfLabel(worksheet, "CCO USER ID");
            string effectiveScoUserId = string.IsNullOrWhiteSpace(scoUserIdFromSheet)
                ? scoUserId
                : scoUserIdFromSheet;

            object? dateRaw = GetRawRightOfLabel(worksheet, "Date");
            string? dateText = GetTextRightOfLabel(worksheet, "Date");

            DateTime? reportDateFromSheet = null;

            if (dateRaw is double oa)
            {
                reportDateFromSheet = DateTime.FromOADate(oa);
            }
            else if (DateTime.TryParse(dateText, out var parsedDate))
            {
                reportDateFromSheet = parsedDate;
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
                if (!string.IsNullOrWhiteSpace(text))
                    headers[col] = text;
            }


            var uploadReport = new UploadReport
            {
                ScoUserId = effectiveScoUserId,
                ReportDate = reportDateFromSheet ?? DateTime.UtcNow,
                FileName =fileName,
                Records = new List<ClientDetails>()
            };


            // Reflection dictionary
            var props = typeof(ClientDetails)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .ToDictionary(p => p.Name.ToLower(), p => p);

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

                if (populated)
                    uploadReport.Records.Add(record);
            }

            _context.UploadReports.Add(uploadReport);
            await _context.SaveChangesAsync();

            return uploadReport;
        }

        public async Task<IQueryable<ClientDetails>> GetAllAsync()
        {
            return await Task.FromResult(_context.ClientDetails.AsQueryable());
        }

        public async Task<List<ClientDetails>> GetByScoUserIdAsync(string scoUserId)
        {
            return await _context.ClientDetails
                  .Where(x => x.UploadReport.ScoUserId == scoUserId)
                  .ToListAsync();
        }

        public async Task<ClientDetails> UpdateAsync(int id, ClientDetails input)
        {
            var existing = await _context.ClientDetails.FindAsync(id);
            _context.Entry(existing).CurrentValues.SetValues(input);
            await _context.SaveChangesAsync();
            return existing;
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
            catch(Exception ex)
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

                if (matches >= 3) // 3+ keyword matches means header row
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