using ClientReport.Dtos;
using ClientReport.Entities;
using HotChocolate.Language;

namespace ClientReport
{
    public interface IClientReportService
    {
        Task<UploadReportResponseDto> UploadReportAsync(IFormFile file, string scoUserId);

        Task<List<ClientDetails>> GetByScoUserIdAsync(string scoUserId);

        Task<ClientDetails> UpdateAsync(int id, ClientDetails input, List<string> providedFields);
        Task<bool> DeleteByScoUserIdAsync(string scoUserId);
    }
}
