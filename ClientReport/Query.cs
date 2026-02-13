using ClientReport.Models;

namespace ClientReport
{
    public class Query
    {

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public async Task<IQueryable<ClientDetails>> GetAllClients(
            [Service] IClientReportService service)
        {
            return await service.GetAllAsync();
        }

        public async Task<List<ClientDetails>> GetByScoUserId(
            string scoUserId,
            [Service] IClientReportService service)
        {
            return await service.GetByScoUserIdAsync(scoUserId);
        }

    }
}
