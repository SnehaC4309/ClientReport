using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class Subscription
{
    public string SubscriptionIdContractNumber { get; set; } = null!;

    public string? EndCustomerId { get; set; }

    public int? ProductId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public DateTime? RenewalDate { get; set; }

    public string? Status { get; set; }

    public string? BillingFrequency { get; set; }

    public string? AutoRenewalTerm { get; set; }

    public virtual ICollection<CustomerProduct> CustomerProduct { get; set; } = new List<CustomerProduct>();

    public virtual Customer? EndCustomer { get; set; }

    public virtual Product? Product { get; set; }
}
