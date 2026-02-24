using ClientReport.Entities;

namespace ClientReport
{
    public class ClientReportDto
    {
        public int Id { get; set; }

        public string ScoUserId { get; set; } = null!;

        public DateTime? ReportDate { get; set; }

        public string FileName { get; set; } = null!;
        public List<ClientDetails>? ClientDetails { get; set; }
    }
}
