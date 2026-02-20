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
                name: "AccountManagers",
                columns: table => new
                {
                    AccountManagerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountManagers", x => x.AccountManagerId);
                });

            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    AddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Street = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    City = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    State = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Province = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.AddressId);
                });

            migrationBuilder.CreateTable(
                name: "Distributors",
                columns: table => new
                {
                    DistributorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Distributors", x => x.DistributorId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOfferName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductFamily = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductGroup = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductSubType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ServiceSku = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "Resellers",
                columns: table => new
                {
                    ResellerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resellers", x => x.ResellerId);
                });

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
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AddressId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_Customers_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClientDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UploadReportId = table.Column<int>(type: "int", nullable: true),
                    ProductOfferName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SubscriptionIdContractNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RenewalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AutoRenewalTerm = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BillingFrequency = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PakSerialNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ParentPakSerialNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MajorMinor = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InstanceNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ParentInstanceNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ServiceLevelOfferType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ServiceSku = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ServiceOfferDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerGu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerGuName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerCounty = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerZipPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Quantity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToGuId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToGuName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToZipPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToGuId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToGuName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToZipPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ResellerId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ResellerName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ResellerCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ResellerGuId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ResellerGuName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WebOrderId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaintenancePoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaintenanceSoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InstalledBaseStatus = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CoveredLineNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReplacementSerialNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PotentialTakeover = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HostMacId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CartonId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductFamily = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductGroup = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductSubType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LastDateOfSupport = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastDateOfSale = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WarrantyType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WarrantyStatus = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WarrantyEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShipDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProductBillToId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToCounty = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToCity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToState = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToProvince = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToCounty = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToCountryRegion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToPostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SmartAccountVirtualAccount = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TotalNetPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ConsumptionHealth = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NextTrueForward = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SiteUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CustomerSuccessManager = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PartnerSuccessManager = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SalesOwner = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CustomerSuccessManagerEmail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PartnerSuccessManagerEmail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SalesOwnerEmail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EligibleForQuoting = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReasonForIneligibility = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientDetails_UploadReports_UploadReportId",
                        column: x => x.UploadReportId,
                        principalTable: "UploadReports",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    ContractId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UploadReportId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    SubscriptionNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RenewalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TotalNetPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MonthlyCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DistributorId = table.Column<int>(type: "int", nullable: true),
                    ProductId1 = table.Column<int>(type: "int", nullable: true),
                    ResellerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.ContractId);
                    table.ForeignKey(
                        name: "FK_Contracts_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contracts_Distributors_DistributorId",
                        column: x => x.DistributorId,
                        principalTable: "Distributors",
                        principalColumn: "DistributorId");
                    table.ForeignKey(
                        name: "FK_Contracts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contracts_Products_ProductId1",
                        column: x => x.ProductId1,
                        principalTable: "Products",
                        principalColumn: "ProductId");
                    table.ForeignKey(
                        name: "FK_Contracts_Resellers_ResellerId",
                        column: x => x.ResellerId,
                        principalTable: "Resellers",
                        principalColumn: "ResellerId");
                    table.ForeignKey(
                        name: "FK_Contracts_UploadReports_UploadReportId",
                        column: x => x.UploadReportId,
                        principalTable: "UploadReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomerRoles",
                columns: table => new
                {
                    CustomerRoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Roletype = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerRoles", x => x.CustomerRoleId);
                    table.ForeignKey(
                        name: "FK_CustomerRoles_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Billings",
                columns: table => new
                {
                    BillingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    BillToAddressId = table.Column<int>(type: "int", nullable: false),
                    BillingFrequency = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Billings", x => x.BillingId);
                    table.ForeignKey(
                        name: "FK_Billings_Addresses_BillToAddressId",
                        column: x => x.BillToAddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Billings_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    SoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WebOrderId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MaintenancePoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MaintenanceSoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Warranties",
                columns: table => new
                {
                    WarrantyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    WarrantyType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WarrantyStatus = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WarrantyEndDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warranties", x => x.WarrantyId);
                    table.ForeignKey(
                        name: "FK_Warranties_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Billings_BillToAddressId",
                table: "Billings",
                column: "BillToAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_ContractId",
                table: "Billings",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientDetails_UploadReportId",
                table: "ClientDetails",
                column: "UploadReportId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_CustomerId",
                table: "Contracts",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_DistributorId",
                table: "Contracts",
                column: "DistributorId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ProductId",
                table: "Contracts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ProductId1",
                table: "Contracts",
                column: "ProductId1");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ResellerId",
                table: "Contracts",
                column: "ResellerId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_UploadReportId",
                table: "Contracts",
                column: "UploadReportId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerRoles_CustomerId",
                table: "CustomerRoles",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_AddressId",
                table: "Customers",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ContractId",
                table: "Orders",
                column: "ContractId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warranties_ContractId",
                table: "Warranties",
                column: "ContractId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountManagers");

            migrationBuilder.DropTable(
                name: "Billings");

            migrationBuilder.DropTable(
                name: "ClientDetails");

            migrationBuilder.DropTable(
                name: "CustomerRoles");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Warranties");

            migrationBuilder.DropTable(
                name: "Contracts");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Distributors");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Resellers");

            migrationBuilder.DropTable(
                name: "UploadReports");

            migrationBuilder.DropTable(
                name: "Addresses");
        }
    }
}
