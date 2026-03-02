using System;
using System.Collections.Generic;

namespace ClientReport.Entities;

public partial class Product
{
    public int Id { get; set; }

    public string? ProductOfferName { get; set; }

    public string? Description { get; set; }

    public string? ServiceSku { get; set; }

    public string? MajorMinor { get; set; }

    public string? InstanceNumber { get; set; }

    public string? ParentInstanceNumber { get; set; }

    public string? PakSerialNumber { get; set; }

    public string? ParentPakSerialNumber { get; set; }

    public string? ProductFamily { get; set; }

    public string? ProductGroup { get; set; }

    public string? ProductSubType { get; set; }

    public int? Quantity { get; set; }

    public decimal? TotalNetPrice { get; set; }

    public decimal? MonthlyCost { get; set; }

    public string? Currency { get; set; }

    public string? ServiceLevelOfferType { get; set; }

    public DateTime? LastDateOfSupport { get; set; }

    public DateTime? LastDateOfSale { get; set; }

    public DateTime? ShipDate { get; set; }

    public string? SiteUrl { get; set; }

    public string? ConsumptionHealth { get; set; }

    public string? NextTrueForward { get; set; }

    public string? EligibleForQuoting { get; set; }

    public string? ReasonForIneligibility { get; set; }

    public string? CustomerSuccessManager { get; set; }

    public string? CustomerSuccessManagerEmail { get; set; }

    public string? PartnerSuccessManager { get; set; }

    public string? PartnerSuccessManagerEmail { get; set; }

    public string? SalesOwner { get; set; }

    public string? SalesOwnerEmail { get; set; }

    public int? UploadReportId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    public virtual UploadReport? UploadReport { get; set; }
}
