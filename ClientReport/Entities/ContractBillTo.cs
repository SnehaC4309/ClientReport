using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class ContractBillTo
{
    public string ContractBillToId { get; set; } = null!;

    public int? CustomerProductId { get; set; }

    public string? ContractBillToName { get; set; }

    public string? ContractBillToGuId { get; set; }

    public string? ContractBillToGuName { get; set; }

    public string? ContractBillToAddress { get; set; }

    public string? ContractBillToCity { get; set; }

    public string? ContractBillToState { get; set; }

    public string? ContractBillToProvince { get; set; }

    public string? ContractBillToCountryRegion { get; set; }

    public string? ContractBillToZipPostalCode { get; set; }

    public virtual CustomerProduct? CustomerProduct { get; set; }
}
