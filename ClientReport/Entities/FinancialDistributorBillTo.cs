using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class FinancialDistributorBillTo
{
    public string FinancialDistributorBillToId { get; set; } = null!;

    public int? UploadReportId { get; set; }

    public string? FinancialDistributorBillToName { get; set; }

    public string? FinancialDistributorBillToGuId { get; set; }

    public string? FinancialDistributorBillToGuName { get; set; }

    public string? FinancialDistributorBillToAddress { get; set; }

    public string? FinancialDistributorBillToCity { get; set; }

    public string? FinancialDistributorBillToState { get; set; }

    public string? FinancialDistributorBillToProvince { get; set; }

    public string? FinancialDistributorBillToCountryRegion { get; set; }

    public string? FinancialDistributorBillToZipPostalCode { get; set; }

    public int Id { get; set; }

    public int? OrderId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual CustomerOrder? Order { get; set; }

    public virtual UploadReport? UploadReport { get; set; }
}
