using ClientReport.Models;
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




        public async Task<UploadReport> UploadReportAsync(IFormFile file, string scoUserId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file.");

            ExcelPackage.License.SetNonCommercialPersonal("YourName");

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                ?? throw new Exception("No worksheet found.");

            if (worksheet.Dimension == null)
                throw new Exception("Worksheet is empty.");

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
                ScoUserId = scoUserId,
                ReportDate = DateTime.UtcNow,
                FileName = file.FileName,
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

                    // Find property by fuzzy match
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
    }

}