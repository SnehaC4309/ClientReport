namespace ClientReport.Dtos
{
    public class UploadReportResponseDto
    {
        public int Id { get; set; }

        public string ScoUserId { get; set; } = null!;

        public DateTime? ReportDate { get; set; }

        public string FileName { get; set; } = null!;
        public List<ClientDetailsDto>? clientDetailsDtos { get; set; }
    }
}
