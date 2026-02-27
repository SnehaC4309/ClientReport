using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class Customer
{
    public string EndCustomerId { get; set; } = null!;

    public string? EndCustomerName { get; set; }

    public string? EndCustomerGu { get; set; }

    public string? EndCustomerGuName { get; set; }

    public string? EndCustomerAddress { get; set; }

    public string? EndCustomerCity { get; set; }

    public string? EndCustomerState { get; set; }

    public string? EndCustomerProvince { get; set; }

    public string? EndCustomerCounty { get; set; }

    public string? EndCustomerCountryRegion { get; set; }

    public string? EndCustomerZipPostalCode { get; set; }

    public string? Industry { get; set; }

    public DateTime? RegistrationDate { get; set; }

    public int? UploadReportId { get; set; }

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    public virtual UploadReport? UploadReport { get; set; }
}
