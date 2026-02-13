using ClientReport.Models;

namespace ClientReport
{
    public interface IClientReportService
    {
        Task<UploadReport> UploadReportAsync(Stream content, string fileName, string contentType, string scoUserId); 
        Task<IQueryable<ClientDetails>> GetAllAsync();

        Task<List<ClientDetails>> GetByScoUserIdAsync(string scoUserId);

        Task<ClientDetails> UpdateAsync(int id, ClientDetails input);

        Task<bool> DeleteByScoUserIdAsync(string scoUserId);
    }
}
