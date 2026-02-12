using ClientReport.Models;

namespace ClientReport
{
    public interface IClientReportService
    {
        Task<UploadReport> UploadReportAsync(IFormFile file, string scoUserId);
    }
}
