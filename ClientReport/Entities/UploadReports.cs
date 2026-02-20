using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class UploadReports
{
    public int Id { get; set; }

    public string ScoUserId { get; set; } = null!;

    public DateTime? ReportDate { get; set; }

    public string FileName { get; set; } = null!;

    public virtual ICollection<ClientDetails> ClientDetails { get; set; } = new List<ClientDetails>();

}
