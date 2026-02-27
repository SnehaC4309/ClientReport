using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class CustomerOrder
{
    public int OrderId { get; set; }

    public string CustomerId { get; set; } = null!;

    public string? SoNumber { get; set; }

    public string? PoNumber { get; set; }

    public string? WebOrderId { get; set; }

    public DateTime? OrderDate { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? Currency { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UploadReportId { get; set; }

    public virtual ICollection<ContractBillTo> ContractBillTos { get; set; } = new List<ContractBillTo>();

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<FinancialDistributorBillTo> FinancialDistributorBillTos { get; set; } = new List<FinancialDistributorBillTo>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductBillTo> ProductBillTos { get; set; } = new List<ProductBillTo>();

    public virtual ICollection<ProductShipTo> ProductShipTos { get; set; } = new List<ProductShipTo>();

    public virtual UploadReport? UploadReport { get; set; }

    public virtual ICollection<Warranty> Warranties { get; set; } = new List<Warranty>();
}
