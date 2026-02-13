using ClientReport.Models;

namespace ClientReport
{
    public class Mutation
    {

        public async Task<UploadReport> UploadReport(
                IFile file,
                string scoUserId,
                [Service] IClientReportService service)
        {
            using var stream = file.OpenReadStream();
            return await service.UploadReportAsync(stream, file.Name, file.ContentType, scoUserId);
        }


        public async Task<ClientDetails> UpdateClient(
            int id,
            ClientDetails input,
            [Service] IClientReportService service)
        {
            return await service.UpdateAsync(id, input);
        }

        public async Task<bool> DeleteByScoUserId(
            string scoUserId,
            [Service] IClientReportService service)
        {
            return await service.DeleteByScoUserIdAsync(scoUserId);
        }

    }
}
