namespace ClientReport.Models
{
    public class UploadReport
    {
        public int Id { get; set; }
        public string ScoUserId { get; set; }
        public DateTime? ReportDate { get; set; }
        public string FileName { get; set; }
        public string Title { get; set; }

        public ICollection<ClientDetails> Records { get; set; }
    }
}
