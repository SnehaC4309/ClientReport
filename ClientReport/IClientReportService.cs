using ClientReport.Models;
using HotChocolate.Language;

namespace ClientReport
{
    public interface IClientReportService
    {
        Task<UploadReport> UploadReportAsync(IFile file, string scoUserId);

        Task<List<ClientDetails>> GetByScoUserIdAsync(string scoUserId);

        Task<ClientDetails> UpdateAsync(
                        int id,
                        ClientDetails input,
                        ISet<string> providedFields,
                        IDictionary<string, IValueNode> nodeMap);
        Task<bool> DeleteByScoUserIdAsync(string scoUserId);
    }
}
