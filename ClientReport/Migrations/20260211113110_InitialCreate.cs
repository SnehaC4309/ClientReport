using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientReport.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UploadReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScoUserId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReportDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UploadReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UploadReportId = table.Column<int>(type: "int", nullable: false),
                    ProductOfferName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SubscriptionIdContractNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RenewalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AutoRenewalTerm = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BillingFrequency = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PakSerialNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ParentPakSerialNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MajorMinor = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InstanceNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ParentInstanceNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ServiceLevelOfferType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ServiceSku = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ServiceOfferDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerGu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerGuName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerCounty = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EndCustomerZipPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    ContractBillToId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToGuId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToGuName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContractBillToZipPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToGuId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToGuName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FinancialDistributorBillToZipPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ResellerId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ResellerName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ResellerCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ResellerGuId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ResellerGuName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WebOrderId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MaintenancePoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MaintenanceSoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InstalledBaseStatus = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CoveredLineNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReplacementSerialNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PotentialTakeover = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    HostMacId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CartonId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductFamily = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductGroup = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductSubType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LastDateOfSupport = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastDateOfSale = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WarrantyType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WarrantyStatus = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WarrantyEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShipDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProductBillToId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductBillToName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductBillToCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductBillToState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductBillToProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductBillToCounty = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductBillToCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductBillToPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToCounty = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductShipToPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SmartAccountVirtualAccount = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TotalNetPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ConsumptionHealth = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NextTrueForward = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SiteUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CustomerSuccessManager = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PartnerSuccessManager = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SalesOwner = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CustomerSuccessManagerEmail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PartnerSuccessManagerEmail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SalesOwnerEmail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EligibleForQuoting = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReasonForIneligibility = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientDetails_UploadReports_UploadReportId",
                        column: x => x.UploadReportId,
                        principalTable: "UploadReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientDetails_UploadReportId",
                table: "ClientDetails",
                column: "UploadReportId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientDetails");

            migrationBuilder.DropTable(
                name: "UploadReports");
        }
    }
}
