using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class ProductBillTo
{
    public string ProductBillToId { get; set; } = null!;

    public string? ProductBillToName { get; set; }

    public string? ProductBillToAddress { get; set; }

    public string? ProductBillToCity { get; set; }

    public string? ProductBillToState { get; set; }

    public string? ProductBillToProvince { get; set; }

    public string? ProductBillToCounty { get; set; }

    public string? ProductBillToCountryRegion { get; set; }

    public string? ProductBillToPostalCode { get; set; }

    public int? OrderId { get; set; }

    public int Id { get; set; }

    public virtual CustomerOrder? Order { get; set; }
}
