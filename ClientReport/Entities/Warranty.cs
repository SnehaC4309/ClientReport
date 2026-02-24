using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class Warranty
{
    public int WarrantyId { get; set; }

    public string? WarrantyType { get; set; }

    public string? WarrantyStatus { get; set; }

    public DateTime? WarrantyEndDate { get; set; }

    public int? OrderId { get; set; }

    public virtual CustomerOrder? Order { get; set; }
}
