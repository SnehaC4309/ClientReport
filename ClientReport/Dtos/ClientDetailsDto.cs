using ClientReport.Entities;

namespace ClientReport.Dtos
{
    public class ClientDetailsDto
    {
        public int Id { get; set; }

        public int? UploadReportId { get; set; }

        public string? ProductOfferName { get; set; }

        public string? Description { get; set; }

        public string? SubscriptionIdContractNumber { get; set; }

        public string? Status { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? RenewalDate { get; set; }

        public string? AutoRenewalTerm { get; set; }

        public string? BillingFrequency { get; set; }

        public string? PakSerialNumber { get; set; }

        public string? ParentPakSerialNumber { get; set; }

        public string? MajorMinor { get; set; }

        public string? InstanceNumber { get; set; }

        public string? ParentInstanceNumber { get; set; }

        public string? ServiceLevelOfferType { get; set; }

        public string? ServiceSku { get; set; }

        public string? ServiceOfferDescription { get; set; }

        public string? EndCustomerGu { get; set; }

        public string? EndCustomerGuName { get; set; }

        public string? EndCustomerId { get; set; }

        public string? EndCustomerName { get; set; }

        public string? EndCustomerAddress { get; set; }

        public string? EndCustomerCity { get; set; }

        public string? EndCustomerState { get; set; }

        public string? EndCustomerProvince { get; set; }

        public string? EndCustomerCounty { get; set; }

        public string? EndCustomerCountryRegion { get; set; }

        public string? EndCustomerZipPostalCode { get; set; }

        public int? Quantity { get; set; }

        public string? ContractBillToId { get; set; }

        public string? ContractBillToName { get; set; }

        public string? ContractBillToGuId { get; set; }

        public string? ContractBillToGuName { get; set; }

        public string? ContractBillToAddress { get; set; }

        public string? ContractBillToCity { get; set; }

        public string? ContractBillToState { get; set; }

        public string? ContractBillToProvince { get; set; }

        public string? ContractBillToCountryRegion { get; set; }

        public string? ContractBillToZipPostalCode { get; set; }

        public string? FinancialDistributorBillToId { get; set; }

        public string? FinancialDistributorBillToName { get; set; }

        public string? FinancialDistributorBillToGuId { get; set; }

        public string? FinancialDistributorBillToGuName { get; set; }

        public string? FinancialDistributorBillToAddress { get; set; }

        public string? FinancialDistributorBillToCity { get; set; }

        public string? FinancialDistributorBillToState { get; set; }

        public string? FinancialDistributorBillToProvince { get; set; }

        public string? FinancialDistributorBillToCountryRegion { get; set; }

        public string? FinancialDistributorBillToZipPostalCode { get; set; }

        public string? ResellerId { get; set; }

        public string? ResellerName { get; set; }

        public string? ResellerCountryRegion { get; set; }

        public string? ResellerGuId { get; set; }

        public string? ResellerGuName { get; set; }

        public string? SoNumber { get; set; }

        public string? PoNumber { get; set; }

        public string? WebOrderId { get; set; }

        public string? MaintenancePoNumber { get; set; }

        public string? MaintenanceSoNumber { get; set; }

        public string? InstalledBaseStatus { get; set; }

        public string? CoveredLineNumber { get; set; }

        public string? ReplacementSerialNumber { get; set; }

        public string? PotentialTakeover { get; set; }

        public string? HostMacId { get; set; }

        public string? CartonId { get; set; }

        public string? ProductFamily { get; set; }

        public string? ProductGroup { get; set; }

        public string? ProductSubType { get; set; }

        public DateTime? LastDateOfSupport { get; set; }

        public DateTime? LastDateOfSale { get; set; }

        public string? ItemType { get; set; }

        public string? WarrantyType { get; set; }

        public string? WarrantyStatus { get; set; }

        public DateTime? WarrantyEndDate { get; set; }

        public DateTime? ShipDate { get; set; }

        public string? ProductBillToId { get; set; }

        public string? ProductBillToName { get; set; }

        public string? ProductBillToAddress { get; set; }

        public string? ProductBillToCity { get; set; }

        public string? ProductBillToState { get; set; }

        public string? ProductBillToProvince { get; set; }

        public string? ProductBillToCounty { get; set; }

        public string? ProductBillToCountryRegion { get; set; }

        public string? ProductBillToPostalCode { get; set; }

        public string? ProductShipToId { get; set; }

        public string? ProductShipToName { get; set; }

        public string? ProductShipToAddress { get; set; }

        public string? ProductShipToCity { get; set; }

        public string? ProductShipToState { get; set; }

        public string? ProductShipToProvince { get; set; }

        public string? ProductShipToCounty { get; set; }

        public string? ProductShipToCountryRegion { get; set; }

        public string? ProductShipToPostalCode { get; set; }

        public string? SmartAccountVirtualAccount { get; set; }

        public decimal? TotalNetPrice { get; set; }

        public decimal? MonthlyCost { get; set; }

        public string? Currency { get; set; }

        public string? ConsumptionHealth { get; set; }

        public string? NextTrueForward { get; set; }

        public string? SiteUrl { get; set; }

        public string? CustomerSuccessManager { get; set; }

        public string? PartnerSuccessManager { get; set; }

        public string? SalesOwner { get; set; }

        public string? CustomerSuccessManagerEmail { get; set; }

        public string? PartnerSuccessManagerEmail { get; set; }

        public string? SalesOwnerEmail { get; set; }

        public string? EligibleForQuoting { get; set; }

        public string? ReasonForIneligibility { get; set; }

    }
}
