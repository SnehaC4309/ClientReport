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

    public virtual ICollection<ContractBillTo> ContractBillTo { get; set; } = new List<ContractBillTo>();

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<FinancialDistributorBillTo> FinancialDistributorBillTo { get; set; } = new List<FinancialDistributorBillTo>();

    public virtual ICollection<OrderItem> OrderItem { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductBillTo> ProductBillTo { get; set; } = new List<ProductBillTo>();

    public virtual ICollection<ProductShipTo> ProductShipTo { get; set; } = new List<ProductShipTo>();

    public virtual ICollection<Warranty> Warranty { get; set; } = new List<Warranty>();
}
