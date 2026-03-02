using System;
using System.Collections.Generic;
using ClientReport.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClientReport;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ClientDetail> ClientDetails { get; set; }

    public virtual DbSet<ContractBillTo> ContractBillTos { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerOrder> CustomerOrders { get; set; }

    public virtual DbSet<FinancialDistributorBillTo> FinancialDistributorBillTos { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductBillTo> ProductBillTos { get; set; }

    public virtual DbSet<ProductShipTo> ProductShipTos { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<UploadReport> UploadReports { get; set; }

    public virtual DbSet<Warranty> Warranties { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClientDetail>(entity =>
        {
            entity.HasIndex(e => e.UploadReportId, "IX_ClientDetails_UploadReportId");

            entity.Property(e => e.AutoRenewalTerm).HasMaxLength(500);
            entity.Property(e => e.BillingFrequency).HasMaxLength(500);
            entity.Property(e => e.CartonId).HasMaxLength(500);
            entity.Property(e => e.ConsumptionHealth).HasMaxLength(500);
            entity.Property(e => e.ContractBillToAddress).HasMaxLength(500);
            entity.Property(e => e.ContractBillToCity).HasMaxLength(500);
            entity.Property(e => e.ContractBillToCountryRegion).HasMaxLength(500);
            entity.Property(e => e.ContractBillToGuId).HasMaxLength(500);
            entity.Property(e => e.ContractBillToGuName).HasMaxLength(500);
            entity.Property(e => e.ContractBillToId).HasMaxLength(500);
            entity.Property(e => e.ContractBillToName).HasMaxLength(500);
            entity.Property(e => e.ContractBillToProvince).HasMaxLength(500);
            entity.Property(e => e.ContractBillToState).HasMaxLength(500);
            entity.Property(e => e.ContractBillToZipPostalCode).HasMaxLength(500);
            entity.Property(e => e.CoveredLineNumber).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Currency).HasMaxLength(500);
            entity.Property(e => e.CustomerSuccessManager).HasMaxLength(500);
            entity.Property(e => e.CustomerSuccessManagerEmail).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.EligibleForQuoting).HasMaxLength(500);
            entity.Property(e => e.EndCustomerAddress).HasMaxLength(500);
            entity.Property(e => e.EndCustomerCity).HasMaxLength(500);
            entity.Property(e => e.EndCustomerCountryRegion).HasMaxLength(500);
            entity.Property(e => e.EndCustomerCounty).HasMaxLength(500);
            entity.Property(e => e.EndCustomerGu).HasMaxLength(500);
            entity.Property(e => e.EndCustomerGuName).HasMaxLength(500);
            entity.Property(e => e.EndCustomerId).HasMaxLength(500);
            entity.Property(e => e.EndCustomerName).HasMaxLength(500);
            entity.Property(e => e.EndCustomerProvince).HasMaxLength(500);
            entity.Property(e => e.EndCustomerState).HasMaxLength(500);
            entity.Property(e => e.EndCustomerZipPostalCode).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToAddress).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToCity).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToCountryRegion).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToGuId).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToGuName).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToId).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToName).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToProvince).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToState).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToZipPostalCode).HasMaxLength(500);
            entity.Property(e => e.HostMacId).HasMaxLength(500);
            entity.Property(e => e.InstalledBaseStatus).HasMaxLength(500);
            entity.Property(e => e.InstanceNumber).HasMaxLength(500);
            entity.Property(e => e.ItemType).HasMaxLength(500);
            entity.Property(e => e.MaintenancePoNumber).HasMaxLength(500);
            entity.Property(e => e.MaintenanceSoNumber).HasMaxLength(500);
            entity.Property(e => e.MajorMinor).HasMaxLength(500);
            entity.Property(e => e.MonthlyCost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NextTrueForward).HasMaxLength(500);
            entity.Property(e => e.PakSerialNumber).HasMaxLength(500);
            entity.Property(e => e.ParentInstanceNumber).HasMaxLength(500);
            entity.Property(e => e.ParentPakSerialNumber).HasMaxLength(500);
            entity.Property(e => e.PartnerSuccessManager).HasMaxLength(500);
            entity.Property(e => e.PartnerSuccessManagerEmail).HasMaxLength(500);
            entity.Property(e => e.PoNumber).HasMaxLength(500);
            entity.Property(e => e.PotentialTakeover).HasMaxLength(500);
            entity.Property(e => e.ProductBillToAddress).HasMaxLength(500);
            entity.Property(e => e.ProductBillToCity).HasMaxLength(500);
            entity.Property(e => e.ProductBillToCountryRegion).HasMaxLength(500);
            entity.Property(e => e.ProductBillToCounty).HasMaxLength(500);
            entity.Property(e => e.ProductBillToId).HasMaxLength(500);
            entity.Property(e => e.ProductBillToName).HasMaxLength(500);
            entity.Property(e => e.ProductBillToPostalCode).HasMaxLength(500);
            entity.Property(e => e.ProductBillToProvince).HasMaxLength(500);
            entity.Property(e => e.ProductBillToState).HasMaxLength(500);
            entity.Property(e => e.ProductFamily).HasMaxLength(500);
            entity.Property(e => e.ProductGroup).HasMaxLength(500);
            entity.Property(e => e.ProductOfferName).HasMaxLength(500);
            entity.Property(e => e.ProductShipToAddress).HasMaxLength(500);
            entity.Property(e => e.ProductShipToCity).HasMaxLength(500);
            entity.Property(e => e.ProductShipToCountryRegion).HasMaxLength(500);
            entity.Property(e => e.ProductShipToCounty).HasMaxLength(500);
            entity.Property(e => e.ProductShipToId).HasMaxLength(500);
            entity.Property(e => e.ProductShipToName).HasMaxLength(500);
            entity.Property(e => e.ProductShipToPostalCode).HasMaxLength(500);
            entity.Property(e => e.ProductShipToProvince).HasMaxLength(500);
            entity.Property(e => e.ProductShipToState).HasMaxLength(500);
            entity.Property(e => e.ProductSubType).HasMaxLength(500);
            entity.Property(e => e.ReasonForIneligibility).HasMaxLength(500);
            entity.Property(e => e.ReplacementSerialNumber).HasMaxLength(500);
            entity.Property(e => e.ResellerCountryRegion).HasMaxLength(500);
            entity.Property(e => e.ResellerGuId).HasMaxLength(500);
            entity.Property(e => e.ResellerGuName).HasMaxLength(500);
            entity.Property(e => e.ResellerId).HasMaxLength(500);
            entity.Property(e => e.ResellerName).HasMaxLength(500);
            entity.Property(e => e.SalesOwner).HasMaxLength(500);
            entity.Property(e => e.SalesOwnerEmail).HasMaxLength(500);
            entity.Property(e => e.ServiceLevelOfferType).HasMaxLength(500);
            entity.Property(e => e.ServiceOfferDescription).HasMaxLength(500);
            entity.Property(e => e.ServiceSku).HasMaxLength(500);
            entity.Property(e => e.SiteUrl).HasMaxLength(500);
            entity.Property(e => e.SmartAccountVirtualAccount).HasMaxLength(500);
            entity.Property(e => e.SoNumber).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(500);
            entity.Property(e => e.SubscriptionIdContractNumber).HasMaxLength(500);
            entity.Property(e => e.TotalNetPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.WarrantyStatus).HasMaxLength(500);
            entity.Property(e => e.WarrantyType).HasMaxLength(500);
            entity.Property(e => e.WebOrderId).HasMaxLength(500);

            entity.HasOne(d => d.UploadReport).WithMany(p => p.ClientDetails).HasForeignKey(d => d.UploadReportId);
        });

        modelBuilder.Entity<ContractBillTo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Contract__3214EC078A095ED1");

            entity.ToTable("ContractBillTo");

            entity.HasIndex(e => e.OrderId, "IX_ContractBillTo_OrderId");

            entity.HasIndex(e => e.UploadReportId, "IX_ContractBillTo_UploadReportId");

            entity.HasIndex(e => e.ContractBillToId, "UQ_ContractBillTo_ContractBillToId").IsUnique();

            entity.Property(e => e.ContractBillToAddress).HasMaxLength(500);
            entity.Property(e => e.ContractBillToCity).HasMaxLength(200);
            entity.Property(e => e.ContractBillToCountryRegion).HasMaxLength(200);
            entity.Property(e => e.ContractBillToGuId).HasMaxLength(100);
            entity.Property(e => e.ContractBillToGuName).HasMaxLength(300);
            entity.Property(e => e.ContractBillToId).HasMaxLength(100);
            entity.Property(e => e.ContractBillToName).HasMaxLength(300);
            entity.Property(e => e.ContractBillToProvince).HasMaxLength(200);
            entity.Property(e => e.ContractBillToState).HasMaxLength(200);
            entity.Property(e => e.ContractBillToZipPostalCode).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Order).WithMany(p => p.ContractBillTos)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_ContractBillTo_CustomerOrder");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.ContractBillTos)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_ContractBillTo_UploadReports");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Customer_Id");

            entity.ToTable("Customer");

            entity.HasIndex(e => e.UploadReportId, "IX_Customer_UploadReportId");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.EndCustomerAddress).HasMaxLength(500);
            entity.Property(e => e.EndCustomerCity).HasMaxLength(200);
            entity.Property(e => e.EndCustomerCountryRegion).HasMaxLength(200);
            entity.Property(e => e.EndCustomerCounty).HasMaxLength(200);
            entity.Property(e => e.EndCustomerGu).HasMaxLength(100);
            entity.Property(e => e.EndCustomerGuName).HasMaxLength(300);
            entity.Property(e => e.EndCustomerId).HasMaxLength(100);
            entity.Property(e => e.EndCustomerName).HasMaxLength(300);
            entity.Property(e => e.EndCustomerProvince).HasMaxLength(200);
            entity.Property(e => e.EndCustomerState).HasMaxLength(200);
            entity.Property(e => e.EndCustomerZipPostalCode).HasMaxLength(50);
            entity.Property(e => e.Industry).HasMaxLength(200);
            entity.Property(e => e.RegistrationDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.Customers)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_Customer_UploadReports");
        });

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__C3905BCF92F48284");

            entity.ToTable("CustomerOrder");

            entity.HasIndex(e => e.CustomerId, "IX_CustomerOrder_CustomerId");

            entity.HasIndex(e => e.UploadReportId, "IX_CustomerOrder_UploadReportId");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Currency).HasMaxLength(10);
            entity.Property(e => e.CustomerId).HasMaxLength(100);
            entity.Property(e => e.OrderDate).HasColumnType("datetime");
            entity.Property(e => e.PoNumber).HasMaxLength(100);
            entity.Property(e => e.SoNumber).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.WebOrderId).HasMaxLength(100);

            entity.HasOne(d => d.UploadReport).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_CustomerOrder_UploadReports");
        });

        modelBuilder.Entity<FinancialDistributorBillTo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Financia__3214EC07C217996D");

            entity.ToTable("FinancialDistributorBillTo");

            entity.HasIndex(e => e.OrderId, "IX_FinancialDistributorBillTo_OrderId");

            entity.HasIndex(e => e.UploadReportId, "IX_FinancialDistributorBillTo_UploadReportId");

            entity.HasIndex(e => e.FinancialDistributorBillToId, "UQ_FinancialDistributorBillTo_ID").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.FinancialDistributorBillToAddress).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToCity).HasMaxLength(200);
            entity.Property(e => e.FinancialDistributorBillToCountryRegion).HasMaxLength(200);
            entity.Property(e => e.FinancialDistributorBillToGuId).HasMaxLength(100);
            entity.Property(e => e.FinancialDistributorBillToGuName).HasMaxLength(300);
            entity.Property(e => e.FinancialDistributorBillToId).HasMaxLength(100);
            entity.Property(e => e.FinancialDistributorBillToName).HasMaxLength(300);
            entity.Property(e => e.FinancialDistributorBillToProvince).HasMaxLength(200);
            entity.Property(e => e.FinancialDistributorBillToState).HasMaxLength(200);
            entity.Property(e => e.FinancialDistributorBillToZipPostalCode).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Order).WithMany(p => p.FinancialDistributorBillTos)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_FinancialDistributorBillTo_CustomerOrder");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.FinancialDistributorBillTos)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_FinancialDistributor_UploadReports");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderIte__57ED06811A7F5E4D");

            entity.ToTable("OrderItem");

            entity.HasIndex(e => e.OrderId, "IX_OrderItem_OrderId");

            entity.HasIndex(e => e.ProductId, "IX_OrderItem_ProductId");

            entity.HasIndex(e => e.UploadReportId, "IX_OrderItem_UploadReportId");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItem_Order");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItem_Product");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_OrderItem_UploadReports");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Product__B40CC6CDF44E2D02");

            entity.ToTable("Product");

            entity.HasIndex(e => e.UploadReportId, "IX_Product_UploadReportId");

            entity.Property(e => e.ConsumptionHealth).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Currency).HasMaxLength(20);
            entity.Property(e => e.CustomerSuccessManager).HasMaxLength(300);
            entity.Property(e => e.CustomerSuccessManagerEmail).HasMaxLength(300);
            entity.Property(e => e.EligibleForQuoting).HasMaxLength(50);
            entity.Property(e => e.InstanceNumber).HasMaxLength(100);
            entity.Property(e => e.LastDateOfSale).HasColumnType("datetime");
            entity.Property(e => e.LastDateOfSupport).HasColumnType("datetime");
            entity.Property(e => e.MajorMinor).HasMaxLength(100);
            entity.Property(e => e.MonthlyCost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NextTrueForward).HasMaxLength(200);
            entity.Property(e => e.PakSerialNumber).HasMaxLength(200);
            entity.Property(e => e.ParentInstanceNumber).HasMaxLength(100);
            entity.Property(e => e.ParentPakSerialNumber).HasMaxLength(200);
            entity.Property(e => e.PartnerSuccessManager).HasMaxLength(300);
            entity.Property(e => e.PartnerSuccessManagerEmail).HasMaxLength(300);
            entity.Property(e => e.ProductFamily).HasMaxLength(200);
            entity.Property(e => e.ProductGroup).HasMaxLength(200);
            entity.Property(e => e.ProductOfferName).HasMaxLength(300);
            entity.Property(e => e.ProductSubType).HasMaxLength(200);
            entity.Property(e => e.SalesOwner).HasMaxLength(300);
            entity.Property(e => e.SalesOwnerEmail).HasMaxLength(300);
            entity.Property(e => e.ServiceLevelOfferType).HasMaxLength(200);
            entity.Property(e => e.ServiceSku).HasMaxLength(200);
            entity.Property(e => e.ShipDate).HasColumnType("datetime");
            entity.Property(e => e.SiteUrl).HasMaxLength(500);
            entity.Property(e => e.TotalNetPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.Products)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_Product_UploadReports");
        });

        modelBuilder.Entity<ProductBillTo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductB__3214EC076D20B483");

            entity.ToTable("ProductBillTo");

            entity.HasIndex(e => e.OrderId, "IX_ProductBillTo_OrderId");

            entity.HasIndex(e => e.UploadReportId, "IX_ProductBillTo_UploadReportId");

            entity.HasIndex(e => e.ProductBillToId, "UQ_ProductBillTo_ProductBillToId").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ProductBillToAddress).HasMaxLength(500);
            entity.Property(e => e.ProductBillToCity).HasMaxLength(200);
            entity.Property(e => e.ProductBillToCountryRegion).HasMaxLength(200);
            entity.Property(e => e.ProductBillToCounty).HasMaxLength(200);
            entity.Property(e => e.ProductBillToId).HasMaxLength(100);
            entity.Property(e => e.ProductBillToName).HasMaxLength(300);
            entity.Property(e => e.ProductBillToPostalCode).HasMaxLength(50);
            entity.Property(e => e.ProductBillToProvince).HasMaxLength(200);
            entity.Property(e => e.ProductBillToState).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Order).WithMany(p => p.ProductBillTos)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_ProductBillTo_CustomerOrder");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.ProductBillTos)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_ProductBillTo_UploadReports");
        });

        modelBuilder.Entity<ProductShipTo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductS__3214EC07CB605B97");

            entity.ToTable("ProductShipTo");

            entity.HasIndex(e => e.OrderId, "IX_ProductShipTo_OrderId");

            entity.HasIndex(e => e.UploadReportId, "IX_ProductShipTo_UploadReportId");

            entity.HasIndex(e => e.ProductShipToId, "UQ_ProductShipTo_ProductShipToId").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ProductShipToAddress).HasMaxLength(500);
            entity.Property(e => e.ProductShipToCity).HasMaxLength(200);
            entity.Property(e => e.ProductShipToCountryRegion).HasMaxLength(200);
            entity.Property(e => e.ProductShipToCounty).HasMaxLength(200);
            entity.Property(e => e.ProductShipToId).HasMaxLength(100);
            entity.Property(e => e.ProductShipToName).HasMaxLength(300);
            entity.Property(e => e.ProductShipToPostalCode).HasMaxLength(50);
            entity.Property(e => e.ProductShipToProvince).HasMaxLength(200);
            entity.Property(e => e.ProductShipToState).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Order).WithMany(p => p.ProductShipTos)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_ProductShipTo_CustomerOrder");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.ProductShipTos)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_ProductShipTo_UploadReports");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Subscrip__3214EC07B0A9EA7A");

            entity.ToTable("Subscription");

            entity.HasIndex(e => e.EndCustomerId, "IX_Subscription_EndCustomerId");

            entity.HasIndex(e => e.ProductId, "IX_Subscription_ProductId");

            entity.HasIndex(e => e.UploadReportId, "IX_Subscription_UploadReportId");

            entity.Property(e => e.AutoRenewalTerm).HasMaxLength(100);
            entity.Property(e => e.BillingFrequency).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.EndCustomerId).HasMaxLength(100);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.RenewalDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(100);
            entity.Property(e => e.SubscriptionIdContractNumber).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Product).WithMany(p => p.Subscriptions)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__Subscript__Produ__52593CB8");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.Subscriptions)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_Subscription_UploadReports");
        });

        modelBuilder.Entity<UploadReport>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.ScoUserId).HasMaxLength(500);
        });

        modelBuilder.Entity<Warranty>(entity =>
        {
            entity.HasKey(e => e.WarrantyId).HasName("PK__Warranty__D5A6F5A6");

            entity.ToTable("Warranty");

            entity.HasIndex(e => e.OrderId, "IX_Warranty_OrderId");

            entity.HasIndex(e => e.UploadReportId, "IX_Warranty_UploadReportId");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.WarrantyEndDate).HasColumnType("datetime");
            entity.Property(e => e.WarrantyStatus).HasMaxLength(200);
            entity.Property(e => e.WarrantyType).HasMaxLength(200);

            entity.HasOne(d => d.Order).WithMany(p => p.Warranties)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_Warrenty_CustomerOrder");

            entity.HasOne(d => d.UploadReport).WithMany(p => p.Warranties)
                .HasForeignKey(d => d.UploadReportId)
                .HasConstraintName("FK_Warranty_UploadReports");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
