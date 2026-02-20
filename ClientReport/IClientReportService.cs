using ClientReport.Entities;
using HotChocolate.Language;

namespace ClientReport
{
    public interface IClientReportService
    {
        Task<UploadReports> UploadReportAsync(IFormFile file, string scoUserId);

        Task<List<ClientDetails>> GetByScoUserIdAsync(string scoUserId);

        Task<ClientDetails> UpdateAsync(int id, ClientDetails input, List<string> providedFields);
        Task<bool> DeleteByScoUserIdAsync(string scoUserId);
    }
}
