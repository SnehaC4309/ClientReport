using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class ProductShipTo
{
    public string ProductShipToId { get; set; } = null!;

    public int? UploadReportId { get; set; }

    public string? ProductShipToName { get; set; }

    public string? ProductShipToAddress { get; set; }

    public string? ProductShipToCity { get; set; }

    public string? ProductShipToState { get; set; }

    public string? ProductShipToProvince { get; set; }

    public string? ProductShipToCounty { get; set; }

    public string? ProductShipToCountryRegion { get; set; }

    public string? ProductShipToPostalCode { get; set; }

    public int Id { get; set; }

    public int? OrderId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual CustomerOrder? Order { get; set; }

    public virtual UploadReport? UploadReport { get; set; }
}
