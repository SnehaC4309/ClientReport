using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class UploadReport
{
    public int Id { get; set; }

    public string ScoUserId { get; set; } = null!;

    public DateTime? ReportDate { get; set; }

    public string FileName { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ClientDetail> ClientDetails { get; set; } = new List<ClientDetail>();

    public virtual ICollection<ContractBillTo> ContractBillTos { get; set; } = new List<ContractBillTo>();

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    public virtual ICollection<FinancialDistributorBillTo> FinancialDistributorBillTos { get; set; } = new List<FinancialDistributorBillTo>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductBillTo> ProductBillTos { get; set; } = new List<ProductBillTo>();

    public virtual ICollection<ProductShipTo> ProductShipTos { get; set; } = new List<ProductShipTo>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    public virtual ICollection<Warranty> Warranties { get; set; } = new List<Warranty>();
}
