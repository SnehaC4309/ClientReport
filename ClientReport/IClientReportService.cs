using ClientReport.Dtos;
using ClientReport.Entities;
using HotChocolate.Language;

namespace ClientReport
{
    public interface IClientReportService
    {
        Task<UploadReportResponseDto> UploadReportAsync(IFormFile file, string scoUserId);

        Task<List<ClientDetail>> GetByScoUserIdAsync(string scoUserId);

        Task<ClientDetail> UpdateAsync(int id, ClientDetail input, List<string> providedFields);
        Task<bool> DeleteByScoUserIdAsync(string scoUserId);
    }
}
