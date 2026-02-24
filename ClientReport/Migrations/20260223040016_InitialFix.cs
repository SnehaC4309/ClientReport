using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientReport.Migrations
{
    /// <inheritdoc />
    public partial class InitialFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountManagers");

            migrationBuilder.DropTable(
                name: "Billings");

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
                name: "Addresses");

            migrationBuilder.CreateTable(
                name: "Address",
                columns: table => new
                {
                    AddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Street = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    State = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ZipPostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Address__091C2AFBE20A1E34", x => x.AddressId);
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    EndCustomerId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EndCustomerName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    EndCustomerGu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EndCustomerGuName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    EndCustomerAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndCustomerCity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EndCustomerState = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EndCustomerProvince = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EndCustomerCounty = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EndCustomerCountryRegion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EndCustomerZipPostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Industry = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Customer__C05BA7D9FC05221E", x => x.EndCustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOfferName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceSku = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MajorMinor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InstanceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ParentInstanceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PakSerialNumber = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ParentPakSerialNumber = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductFamily = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductGroup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductSubType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    TotalNetPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ServiceLevelOfferType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastDateOfSupport = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastDateOfSale = table.Column<DateTime>(type: "datetime", nullable: true),
                    ShipDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    SiteUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ConsumptionHealth = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NextTrueForward = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EligibleForQuoting = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReasonForIneligibility = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerSuccessManager = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CustomerSuccessManagerEmail = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PartnerSuccessManager = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PartnerSuccessManagerEmail = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SalesOwner = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SalesOwnerEmail = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Product__B40CC6CDF44E2D02", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerOrder",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    WebOrderId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrderDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Customer__C3905BCF92F48284", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Order_Customer",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "EndCustomerId");
                });

            migrationBuilder.CreateTable(
                name: "Subscription",
                columns: table => new
                {
                    SubscriptionIdContractNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EndCustomerId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RenewalDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BillingFrequency = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AutoRenewalTerm = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Subscrip__C0232F32E532D6EA", x => x.SubscriptionIdContractNumber);
                    table.ForeignKey(
                        name: "FK__Subscript__EndCu__5165187F",
                        column: x => x.EndCustomerId,
                        principalTable: "Customer",
                        principalColumn: "EndCustomerId");
                    table.ForeignKey(
                        name: "FK__Subscript__Produ__52593CB8",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "ProductId");
                });

            migrationBuilder.CreateTable(
                name: "OrderItem",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__OrderIte__57ED06811A7F5E4D", x => x.OrderItemId);
                    table.ForeignKey(
                        name: "FK_OrderItem_Order",
                        column: x => x.OrderId,
                        principalTable: "CustomerOrder",
                        principalColumn: "OrderId");
                    table.ForeignKey(
                        name: "FK_OrderItem_Product",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "ProductId");
                });

            migrationBuilder.CreateTable(
                name: "CustomerProduct",
                columns: table => new
                {
                    CustomerProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EndCustomerId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    SubscriptionIdContractNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    WebOrderId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaintenancePoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaintenanceSoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InstalledBaseStatus = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    TotalNetPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    LastUpdated = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Customer__D0B6075746DA3B8C", x => x.CustomerProductID);
                    table.ForeignKey(
                        name: "FK__CustomerP__EndCu__571DF1D5",
                        column: x => x.EndCustomerId,
                        principalTable: "Customer",
                        principalColumn: "EndCustomerId");
                    table.ForeignKey(
                        name: "FK__CustomerP__Produ__5812160E",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "ProductId");
                    table.ForeignKey(
                        name: "FK__CustomerP__Subsc__59063A47",
                        column: x => x.SubscriptionIdContractNumber,
                        principalTable: "Subscription",
                        principalColumn: "SubscriptionIdContractNumber");
                });

            migrationBuilder.CreateTable(
                name: "ContractBillTo",
                columns: table => new
                {
                    ContractBillToId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerProductID = table.Column<int>(type: "int", nullable: true),
                    ContractBillToName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ContractBillToGuId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContractBillToGuName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ContractBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContractBillToCity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContractBillToState = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContractBillToProvince = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContractBillToCountryRegion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContractBillToZipPostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Contract__37B60BE45076D81A", x => x.ContractBillToId);
                    table.ForeignKey(
                        name: "FK__ContractB__Custo__5BE2A6F2",
                        column: x => x.CustomerProductID,
                        principalTable: "CustomerProduct",
                        principalColumn: "CustomerProductID");
                });

            migrationBuilder.CreateTable(
                name: "FinancialDistributorBillTo",
                columns: table => new
                {
                    FinancialDistributorBillToId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerProductID = table.Column<int>(type: "int", nullable: true),
                    FinancialDistributorBillToName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FinancialDistributorBillToGuId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FinancialDistributorBillToGuName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FinancialDistributorBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FinancialDistributorBillToCity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FinancialDistributorBillToState = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FinancialDistributorBillToProvince = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FinancialDistributorBillToCountryRegion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FinancialDistributorBillToZipPostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Financia__63805DD9CBF9988F", x => x.FinancialDistributorBillToId);
                    table.ForeignKey(
                        name: "FK__Financial__Custo__5EBF139D",
                        column: x => x.CustomerProductID,
                        principalTable: "CustomerProduct",
                        principalColumn: "CustomerProductID");
                });

            migrationBuilder.CreateTable(
                name: "ProductBillTo",
                columns: table => new
                {
                    ProductBillToId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerProductID = table.Column<int>(type: "int", nullable: true),
                    ProductBillToName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ProductBillToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductBillToCity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductBillToState = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductBillToProvince = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductBillToCounty = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductBillToCountryRegion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductBillToPostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ProductB__80DA6E65BE201D66", x => x.ProductBillToId);
                    table.ForeignKey(
                        name: "FK__ProductBi__Custo__619B8048",
                        column: x => x.CustomerProductID,
                        principalTable: "CustomerProduct",
                        principalColumn: "CustomerProductID");
                });

            migrationBuilder.CreateTable(
                name: "ProductShipTo",
                columns: table => new
                {
                    ProductShipToId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerProductID = table.Column<int>(type: "int", nullable: true),
                    ProductShipToName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ProductShipToAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProductShipToCity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductShipToState = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductShipToProvince = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductShipToCounty = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductShipToCountryRegion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductShipToPostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ProductS__C328B9AA1ED49E76", x => x.ProductShipToId);
                    table.ForeignKey(
                        name: "FK__ProductSh__Custo__6477ECF3",
                        column: x => x.CustomerProductID,
                        principalTable: "CustomerProduct",
                        principalColumn: "CustomerProductID");
                });

            migrationBuilder.CreateTable(
                name: "Warranty",
                columns: table => new
                {
                    WarrantyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerProductID = table.Column<int>(type: "int", nullable: true),
                    WarrantyType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    WarrantyStatus = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    WarrantyEndDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Warranty__D5A6F5A6", x => x.WarrantyId);
                    table.ForeignKey(
                        name: "FK_Warranty_CustomerProduct",
                        column: x => x.CustomerProductID,
                        principalTable: "CustomerProduct",
                        principalColumn: "CustomerProductID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContractBillTo_CustomerProductID",
                table: "ContractBillTo",
                column: "CustomerProductID");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerOrder_CustomerId",
                table: "CustomerOrder",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProduct_EndCustomerId",
                table: "CustomerProduct",
                column: "EndCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProduct_ProductId",
                table: "CustomerProduct",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProduct_SubscriptionIdContractNumber",
                table: "CustomerProduct",
                column: "SubscriptionIdContractNumber");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialDistributorBillTo_CustomerProductID",
                table: "FinancialDistributorBillTo",
                column: "CustomerProductID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_OrderId",
                table: "OrderItem",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_ProductId",
                table: "OrderItem",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBillTo_CustomerProductID",
                table: "ProductBillTo",
                column: "CustomerProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductShipTo_CustomerProductID",
                table: "ProductShipTo",
                column: "CustomerProductID");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_EndCustomerId",
                table: "Subscription",
                column: "EndCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_ProductId",
                table: "Subscription",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Warranty_CustomerProductID",
                table: "Warranty",
                column: "CustomerProductID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Address");

            migrationBuilder.DropTable(
                name: "ContractBillTo");

            migrationBuilder.DropTable(
                name: "FinancialDistributorBillTo");

            migrationBuilder.DropTable(
                name: "OrderItem");

            migrationBuilder.DropTable(
                name: "ProductBillTo");

            migrationBuilder.DropTable(
                name: "ProductShipTo");

            migrationBuilder.DropTable(
                name: "Warranty");

            migrationBuilder.DropTable(
                name: "CustomerOrder");

            migrationBuilder.DropTable(
                name: "CustomerProduct");

            migrationBuilder.DropTable(
                name: "Subscription");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.CreateTable(
                name: "AccountManagers",
                columns: table => new
                {
                    AccountManagerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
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
                    City = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Province = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    State = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Street = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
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
                    ProductFamily = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductGroup = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductOfferName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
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
                    Country = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resellers", x => x.ResellerId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AddressId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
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
                name: "Contracts",
                columns: table => new
                {
                    ContractId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    UploadReportId = table.Column<int>(type: "int", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DistributorId = table.Column<int>(type: "int", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MonthlyCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductId1 = table.Column<int>(type: "int", nullable: true),
                    RenewalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResellerId = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SubscriptionNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TotalNetPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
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
                    BillToAddressId = table.Column<int>(type: "int", nullable: false),
                    ContractId = table.Column<int>(type: "int", nullable: false),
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
                        onDelete: ReferentialAction.Cascade);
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
                    MaintenancePoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MaintenanceSoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SoNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WebOrderId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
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
                    WarrantyEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WarrantyStatus = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WarrantyType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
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
    }
}
