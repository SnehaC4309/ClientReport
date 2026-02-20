using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class CustomerProduct
{
    public int CustomerProductId { get; set; }

    public string? EndCustomerId { get; set; }

    public int? ProductId { get; set; }

    public string? SubscriptionIdContractNumber { get; set; }

    public string? PoNumber { get; set; }

    public string? SoNumber { get; set; }

    public string? WebOrderId { get; set; }

    public string? MaintenancePoNumber { get; set; }

    public string? MaintenanceSoNumber { get; set; }

    public string? InstalledBaseStatus { get; set; }

    public int? Quantity { get; set; }

    public decimal? TotalNetPrice { get; set; }

    public decimal? MonthlyCost { get; set; }

    public string? Currency { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? LastUpdated { get; set; }

    public virtual ICollection<ContractBillTo> ContractBillTo { get; set; } = new List<ContractBillTo>();

    public virtual Customer? EndCustomer { get; set; }

    public virtual ICollection<FinancialDistributorBillTo> FinancialDistributorBillTo { get; set; } = new List<FinancialDistributorBillTo>();

    public virtual Product? Product { get; set; }

    public virtual ICollection<ProductBillTo> ProductBillTo { get; set; } = new List<ProductBillTo>();

    public virtual ICollection<ProductShipTo> ProductShipTo { get; set; } = new List<ProductShipTo>();

    public virtual Subscription? SubscriptionIdContractNumberNavigation { get; set; }
}
