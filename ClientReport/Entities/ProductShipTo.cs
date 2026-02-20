using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class ProductShipTo
{
    public string ProductShipToId { get; set; } = null!;

    public int? CustomerProductId { get; set; }

    public string? ProductShipToName { get; set; }

    public string? ProductShipToAddress { get; set; }

    public string? ProductShipToCity { get; set; }

    public string? ProductShipToState { get; set; }

    public string? ProductShipToProvince { get; set; }

    public string? ProductShipToCounty { get; set; }

    public string? ProductShipToCountryRegion { get; set; }

    public string? ProductShipToPostalCode { get; set; }

    public virtual CustomerProduct? CustomerProduct { get; set; }
}
