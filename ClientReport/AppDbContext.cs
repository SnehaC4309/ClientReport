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

    public virtual DbSet<Address> Address { get; set; }

    public virtual DbSet<ClientDetails> ClientDetails { get; set; }

    public virtual DbSet<ContractBillTo> ContractBillTo { get; set; }

    public virtual DbSet<Customer> Customer { get; set; }

    public virtual DbSet<CustomerOrder> CustomerOrder { get; set; }

    public virtual DbSet<CustomerProduct> CustomerProduct { get; set; }

    public virtual DbSet<FinancialDistributorBillTo> FinancialDistributorBillTo { get; set; }

    public virtual DbSet<OrderItem> OrderItem { get; set; }

    public virtual DbSet<Product> Product { get; set; }

    public virtual DbSet<ProductBillTo> ProductBillTo { get; set; }

    public virtual DbSet<ProductShipTo> ProductShipTo { get; set; }

    public virtual DbSet<Subscription> Subscription { get; set; }

    public virtual DbSet<UploadReports> UploadReports { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("PK__Address__091C2AFBE20A1E34");

            entity.Property(e => e.City).HasMaxLength(200);
            entity.Property(e => e.Country).HasMaxLength(200);
            entity.Property(e => e.State).HasMaxLength(200);
            entity.Property(e => e.Street).HasMaxLength(500);
            entity.Property(e => e.ZipPostalCode).HasMaxLength(50);
        });

        modelBuilder.Entity<ClientDetails>(entity =>
        {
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
            entity.Property(e => e.Quantity).HasMaxLength(500);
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
            entity.HasKey(e => e.ContractBillToId).HasName("PK__Contract__37B60BE45076D81A");

            entity.Property(e => e.ContractBillToId).HasMaxLength(100);
            entity.Property(e => e.ContractBillToAddress).HasMaxLength(500);
            entity.Property(e => e.ContractBillToCity).HasMaxLength(200);
            entity.Property(e => e.ContractBillToCountryRegion).HasMaxLength(200);
            entity.Property(e => e.ContractBillToGuId).HasMaxLength(100);
            entity.Property(e => e.ContractBillToGuName).HasMaxLength(300);
            entity.Property(e => e.ContractBillToName).HasMaxLength(300);
            entity.Property(e => e.ContractBillToProvince).HasMaxLength(200);
            entity.Property(e => e.ContractBillToState).HasMaxLength(200);
            entity.Property(e => e.ContractBillToZipPostalCode).HasMaxLength(50);
            entity.Property(e => e.CustomerProductId).HasColumnName("CustomerProductID");

            entity.HasOne(d => d.CustomerProduct).WithMany(p => p.ContractBillTo)
                .HasForeignKey(d => d.CustomerProductId)
                .HasConstraintName("FK__ContractB__Custo__5BE2A6F2");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.EndCustomerId).HasName("PK__Customer__C05BA7D9FC05221E");

            entity.Property(e => e.EndCustomerId).HasMaxLength(100);
            entity.Property(e => e.EndCustomerAddress).HasMaxLength(500);
            entity.Property(e => e.EndCustomerCity).HasMaxLength(200);
            entity.Property(e => e.EndCustomerCountryRegion).HasMaxLength(200);
            entity.Property(e => e.EndCustomerCounty).HasMaxLength(200);
            entity.Property(e => e.EndCustomerGu).HasMaxLength(100);
            entity.Property(e => e.EndCustomerGuName).HasMaxLength(300);
            entity.Property(e => e.EndCustomerName).HasMaxLength(300);
            entity.Property(e => e.EndCustomerProvince).HasMaxLength(200);
            entity.Property(e => e.EndCustomerState).HasMaxLength(200);
            entity.Property(e => e.EndCustomerZipPostalCode).HasMaxLength(50);
            entity.Property(e => e.Industry).HasMaxLength(200);
            entity.Property(e => e.RegistrationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Customer__C3905BCF92F48284");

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
            entity.Property(e => e.WebOrderId).HasMaxLength(100);

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerOrder)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Customer");
        });

        modelBuilder.Entity<CustomerProduct>(entity =>
        {
            entity.HasKey(e => e.CustomerProductId).HasName("PK__Customer__D0B6075746DA3B8C");

            entity.Property(e => e.CustomerProductId).HasColumnName("CustomerProductID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Currency).HasMaxLength(20);
            entity.Property(e => e.EndCustomerId).HasMaxLength(100);
            entity.Property(e => e.InstalledBaseStatus).HasMaxLength(200);
            entity.Property(e => e.LastUpdated).HasColumnType("datetime");
            entity.Property(e => e.MaintenancePoNumber).HasMaxLength(100);
            entity.Property(e => e.MaintenanceSoNumber).HasMaxLength(100);
            entity.Property(e => e.MonthlyCost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PoNumber).HasMaxLength(100);
            entity.Property(e => e.SoNumber).HasMaxLength(100);
            entity.Property(e => e.SubscriptionIdContractNumber).HasMaxLength(100);
            entity.Property(e => e.TotalNetPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.WebOrderId).HasMaxLength(100);

            entity.HasOne(d => d.EndCustomer).WithMany(p => p.CustomerProduct)
                .HasForeignKey(d => d.EndCustomerId)
                .HasConstraintName("FK__CustomerP__EndCu__571DF1D5");

            entity.HasOne(d => d.Product).WithMany(p => p.CustomerProduct)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__CustomerP__Produ__5812160E");

            entity.HasOne(d => d.SubscriptionIdContractNumberNavigation).WithMany(p => p.CustomerProduct)
                .HasForeignKey(d => d.SubscriptionIdContractNumber)
                .HasConstraintName("FK__CustomerP__Subsc__59063A47");
        });

        modelBuilder.Entity<FinancialDistributorBillTo>(entity =>
        {
            entity.HasKey(e => e.FinancialDistributorBillToId).HasName("PK__Financia__63805DD9CBF9988F");

            entity.Property(e => e.FinancialDistributorBillToId).HasMaxLength(100);
            entity.Property(e => e.CustomerProductId).HasColumnName("CustomerProductID");
            entity.Property(e => e.FinancialDistributorBillToAddress).HasMaxLength(500);
            entity.Property(e => e.FinancialDistributorBillToCity).HasMaxLength(200);
            entity.Property(e => e.FinancialDistributorBillToCountryRegion).HasMaxLength(200);
            entity.Property(e => e.FinancialDistributorBillToGuId).HasMaxLength(100);
            entity.Property(e => e.FinancialDistributorBillToGuName).HasMaxLength(300);
            entity.Property(e => e.FinancialDistributorBillToName).HasMaxLength(300);
            entity.Property(e => e.FinancialDistributorBillToProvince).HasMaxLength(200);
            entity.Property(e => e.FinancialDistributorBillToState).HasMaxLength(200);
            entity.Property(e => e.FinancialDistributorBillToZipPostalCode).HasMaxLength(50);

            entity.HasOne(d => d.CustomerProduct).WithMany(p => p.FinancialDistributorBillTo)
                .HasForeignKey(d => d.CustomerProductId)
                .HasConstraintName("FK__Financial__Custo__5EBF139D");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PK__OrderIte__57ED06811A7F5E4D");

            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItem)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItem_Order");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItem)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItem_Product");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__Product__B40CC6CDF44E2D02");

            entity.Property(e => e.ConsumptionHealth).HasMaxLength(200);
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
            entity.Property(e => e.WarrantyEndDate).HasColumnType("datetime");
            entity.Property(e => e.WarrantyStatus).HasMaxLength(200);
            entity.Property(e => e.WarrantyType).HasMaxLength(200);
        });

        modelBuilder.Entity<ProductBillTo>(entity =>
        {
            entity.HasKey(e => e.ProductBillToId).HasName("PK__ProductB__80DA6E65BE201D66");

            entity.Property(e => e.ProductBillToId).HasMaxLength(100);
            entity.Property(e => e.CustomerProductId).HasColumnName("CustomerProductID");
            entity.Property(e => e.ProductBillToAddress).HasMaxLength(500);
            entity.Property(e => e.ProductBillToCity).HasMaxLength(200);
            entity.Property(e => e.ProductBillToCountryRegion).HasMaxLength(200);
            entity.Property(e => e.ProductBillToCounty).HasMaxLength(200);
            entity.Property(e => e.ProductBillToName).HasMaxLength(300);
            entity.Property(e => e.ProductBillToPostalCode).HasMaxLength(50);
            entity.Property(e => e.ProductBillToProvince).HasMaxLength(200);
            entity.Property(e => e.ProductBillToState).HasMaxLength(200);

            entity.HasOne(d => d.CustomerProduct).WithMany(p => p.ProductBillTo)
                .HasForeignKey(d => d.CustomerProductId)
                .HasConstraintName("FK__ProductBi__Custo__619B8048");
        });

        modelBuilder.Entity<ProductShipTo>(entity =>
        {
            entity.HasKey(e => e.ProductShipToId).HasName("PK__ProductS__C328B9AA1ED49E76");

            entity.Property(e => e.ProductShipToId).HasMaxLength(100);
            entity.Property(e => e.CustomerProductId).HasColumnName("CustomerProductID");
            entity.Property(e => e.ProductShipToAddress).HasMaxLength(500);
            entity.Property(e => e.ProductShipToCity).HasMaxLength(200);
            entity.Property(e => e.ProductShipToCountryRegion).HasMaxLength(200);
            entity.Property(e => e.ProductShipToCounty).HasMaxLength(200);
            entity.Property(e => e.ProductShipToName).HasMaxLength(300);
            entity.Property(e => e.ProductShipToPostalCode).HasMaxLength(50);
            entity.Property(e => e.ProductShipToProvince).HasMaxLength(200);
            entity.Property(e => e.ProductShipToState).HasMaxLength(200);

            entity.HasOne(d => d.CustomerProduct).WithMany(p => p.ProductShipTo)
                .HasForeignKey(d => d.CustomerProductId)
                .HasConstraintName("FK__ProductSh__Custo__6477ECF3");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionIdContractNumber).HasName("PK__Subscrip__C0232F32E532D6EA");

            entity.Property(e => e.SubscriptionIdContractNumber).HasMaxLength(100);
            entity.Property(e => e.AutoRenewalTerm).HasMaxLength(100);
            entity.Property(e => e.BillingFrequency).HasMaxLength(100);
            entity.Property(e => e.EndCustomerId).HasMaxLength(100);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.RenewalDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(100);

            entity.HasOne(d => d.EndCustomer).WithMany(p => p.Subscription)
                .HasForeignKey(d => d.EndCustomerId)
                .HasConstraintName("FK__Subscript__EndCu__5165187F");

            entity.HasOne(d => d.Product).WithMany(p => p.Subscription)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__Subscript__Produ__52593CB8");
        });

        modelBuilder.Entity<UploadReports>(entity =>
        {
            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.ScoUserId).HasMaxLength(500);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
