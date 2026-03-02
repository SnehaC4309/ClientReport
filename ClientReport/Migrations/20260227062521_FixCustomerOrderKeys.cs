using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientReport.Migrations
{
    /// <inheritdoc />
    public partial class FixCustomerOrderKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__ContractB__Custo__5BE2A6F2",
                table: "ContractBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK__Financial__Custo__5EBF139D",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK__ProductBi__Custo__619B8048",
                table: "ProductBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK__ProductSh__Custo__6477ECF3",
                table: "ProductShipTo");

            migrationBuilder.DropForeignKey(
                name: "FK_Warranty_CustomerProduct",
                table: "Warranty");

            migrationBuilder.DropTable(
                name: "Address");

            migrationBuilder.DropTable(
                name: "CustomerProduct");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Subscrip__C0232F32E532D6EA",
                table: "Subscription");

            migrationBuilder.DropPrimaryKey(
                name: "PK__ProductS__C328B9AA1ED49E76",
                table: "ProductShipTo");

            migrationBuilder.DropPrimaryKey(
                name: "PK__ProductB__80DA6E65BE201D66",
                table: "ProductBillTo");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Financia__63805DD9CBF9988F",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Contract__37B60BE45076D81A",
                table: "ContractBillTo");

            migrationBuilder.RenameColumn(
                name: "CustomerProductID",
                table: "Warranty",
                newName: "UploadReportId");

            migrationBuilder.RenameIndex(
                name: "IX_Warranty_CustomerProductID",
                table: "Warranty",
                newName: "IX_Warranty_UploadReportId");

            migrationBuilder.RenameColumn(
                name: "CustomerProductID",
                table: "ProductShipTo",
                newName: "UploadReportId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductShipTo_CustomerProductID",
                table: "ProductShipTo",
                newName: "IX_ProductShipTo_UploadReportId");

            migrationBuilder.RenameColumn(
                name: "CustomerProductID",
                table: "ProductBillTo",
                newName: "UploadReportId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductBillTo_CustomerProductID",
                table: "ProductBillTo",
                newName: "IX_ProductBillTo_UploadReportId");

            migrationBuilder.RenameColumn(
                name: "CustomerProductID",
                table: "FinancialDistributorBillTo",
                newName: "UploadReportId");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialDistributorBillTo_CustomerProductID",
                table: "FinancialDistributorBillTo",
                newName: "IX_FinancialDistributorBillTo_UploadReportId");

            migrationBuilder.RenameColumn(
                name: "CustomerProductID",
                table: "ContractBillTo",
                newName: "UploadReportId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractBillTo_CustomerProductID",
                table: "ContractBillTo",
                newName: "IX_ContractBillTo_UploadReportId");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "Warranty",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Subscription",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "UploadReportId",
                table: "Subscription",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "ProductShipTo",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "ProductShipTo",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "ProductBillTo",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "ProductBillTo",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UploadReportId",
                table: "Product",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UploadReportId",
                table: "OrderItem",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "FinancialDistributorBillTo",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "FinancialDistributorBillTo",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UploadReportId",
                table: "CustomerOrder",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UploadReportId",
                table: "Customer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "ContractBillTo",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "ContractBillTo",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "ClientDetails",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK__Subscrip__3214EC07B0A9EA7A",
                table: "Subscription",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__ProductS__3214EC07CB605B97",
                table: "ProductShipTo",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__ProductB__3214EC076D20B483",
                table: "ProductBillTo",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Financia__3214EC07C217996D",
                table: "FinancialDistributorBillTo",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Contract__3214EC078A095ED1",
                table: "ContractBillTo",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Warranty_OrderId",
                table: "Warranty",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_UploadReportId",
                table: "Subscription",
                column: "UploadReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductShipTo_OrderId",
                table: "ProductShipTo",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "UQ_ProductShipTo_ProductShipToId",
                table: "ProductShipTo",
                column: "ProductShipToId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductBillTo_OrderId",
                table: "ProductBillTo",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "UQ_ProductBillTo_ProductBillToId",
                table: "ProductBillTo",
                column: "ProductBillToId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_UploadReportId",
                table: "Product",
                column: "UploadReportId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_UploadReportId",
                table: "OrderItem",
                column: "UploadReportId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialDistributorBillTo_OrderId",
                table: "FinancialDistributorBillTo",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "UQ_FinancialDistributorBillTo_ID",
                table: "FinancialDistributorBillTo",
                column: "FinancialDistributorBillToId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerOrder_UploadReportId",
                table: "CustomerOrder",
                column: "UploadReportId");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_UploadReportId",
                table: "Customer",
                column: "UploadReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractBillTo_OrderId",
                table: "ContractBillTo",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "UQ_ContractBillTo_ContractBillToId",
                table: "ContractBillTo",
                column: "ContractBillToId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractBillTo_CustomerOrder",
                table: "ContractBillTo",
                column: "OrderId",
                principalTable: "CustomerOrder",
                principalColumn: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractBillTo_UploadReports",
                table: "ContractBillTo",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Customer_UploadReports",
                table: "Customer",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerOrder_UploadReports",
                table: "CustomerOrder",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FinancialDistributorBillTo_CustomerOrder",
                table: "FinancialDistributorBillTo",
                column: "OrderId",
                principalTable: "CustomerOrder",
                principalColumn: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_FinancialDistributor_UploadReports",
                table: "FinancialDistributorBillTo",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItem_UploadReports",
                table: "OrderItem",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_UploadReports",
                table: "Product",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductBillTo_CustomerOrder",
                table: "ProductBillTo",
                column: "OrderId",
                principalTable: "CustomerOrder",
                principalColumn: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductBillTo_UploadReports",
                table: "ProductBillTo",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductShipTo_CustomerOrder",
                table: "ProductShipTo",
                column: "OrderId",
                principalTable: "CustomerOrder",
                principalColumn: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductShipTo_UploadReports",
                table: "ProductShipTo",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscription_UploadReports",
                table: "Subscription",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Warranty_UploadReports",
                table: "Warranty",
                column: "UploadReportId",
                principalTable: "UploadReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Warrenty_CustomerOrder",
                table: "Warranty",
                column: "OrderId",
                principalTable: "CustomerOrder",
                principalColumn: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractBillTo_CustomerOrder",
                table: "ContractBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractBillTo_UploadReports",
                table: "ContractBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK_Customer_UploadReports",
                table: "Customer");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerOrder_UploadReports",
                table: "CustomerOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_FinancialDistributorBillTo_CustomerOrder",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK_FinancialDistributor_UploadReports",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItem_UploadReports",
                table: "OrderItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_UploadReports",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductBillTo_CustomerOrder",
                table: "ProductBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductBillTo_UploadReports",
                table: "ProductBillTo");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductShipTo_CustomerOrder",
                table: "ProductShipTo");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductShipTo_UploadReports",
                table: "ProductShipTo");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscription_UploadReports",
                table: "Subscription");

            migrationBuilder.DropForeignKey(
                name: "FK_Warranty_UploadReports",
                table: "Warranty");

            migrationBuilder.DropForeignKey(
                name: "FK_Warrenty_CustomerOrder",
                table: "Warranty");

            migrationBuilder.DropIndex(
                name: "IX_Warranty_OrderId",
                table: "Warranty");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Subscrip__3214EC07B0A9EA7A",
                table: "Subscription");

            migrationBuilder.DropIndex(
                name: "IX_Subscription_UploadReportId",
                table: "Subscription");

            migrationBuilder.DropPrimaryKey(
                name: "PK__ProductS__3214EC07CB605B97",
                table: "ProductShipTo");

            migrationBuilder.DropIndex(
                name: "IX_ProductShipTo_OrderId",
                table: "ProductShipTo");

            migrationBuilder.DropIndex(
                name: "UQ_ProductShipTo_ProductShipToId",
                table: "ProductShipTo");

            migrationBuilder.DropPrimaryKey(
                name: "PK__ProductB__3214EC076D20B483",
                table: "ProductBillTo");

            migrationBuilder.DropIndex(
                name: "IX_ProductBillTo_OrderId",
                table: "ProductBillTo");

            migrationBuilder.DropIndex(
                name: "UQ_ProductBillTo_ProductBillToId",
                table: "ProductBillTo");

            migrationBuilder.DropIndex(
                name: "IX_Product_UploadReportId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_OrderItem_UploadReportId",
                table: "OrderItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Financia__3214EC07C217996D",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropIndex(
                name: "IX_FinancialDistributorBillTo_OrderId",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropIndex(
                name: "UQ_FinancialDistributorBillTo_ID",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropIndex(
                name: "IX_CustomerOrder_UploadReportId",
                table: "CustomerOrder");

            migrationBuilder.DropIndex(
                name: "IX_Customer_UploadReportId",
                table: "Customer");

            migrationBuilder.DropPrimaryKey(
                name: "PK__Contract__3214EC078A095ED1",
                table: "ContractBillTo");

            migrationBuilder.DropIndex(
                name: "IX_ContractBillTo_OrderId",
                table: "ContractBillTo");

            migrationBuilder.DropIndex(
                name: "UQ_ContractBillTo_ContractBillToId",
                table: "ContractBillTo");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Warranty");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Subscription");

            migrationBuilder.DropColumn(
                name: "UploadReportId",
                table: "Subscription");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ProductShipTo");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "ProductShipTo");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ProductBillTo");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "ProductBillTo");

            migrationBuilder.DropColumn(
                name: "UploadReportId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "UploadReportId",
                table: "OrderItem");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "FinancialDistributorBillTo");

            migrationBuilder.DropColumn(
                name: "UploadReportId",
                table: "CustomerOrder");

            migrationBuilder.DropColumn(
                name: "UploadReportId",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ContractBillTo");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "ContractBillTo");

            migrationBuilder.RenameColumn(
                name: "UploadReportId",
                table: "Warranty",
                newName: "CustomerProductID");

            migrationBuilder.RenameIndex(
                name: "IX_Warranty_UploadReportId",
                table: "Warranty",
                newName: "IX_Warranty_CustomerProductID");

            migrationBuilder.RenameColumn(
                name: "UploadReportId",
                table: "ProductShipTo",
                newName: "CustomerProductID");

            migrationBuilder.RenameIndex(
                name: "IX_ProductShipTo_UploadReportId",
                table: "ProductShipTo",
                newName: "IX_ProductShipTo_CustomerProductID");

            migrationBuilder.RenameColumn(
                name: "UploadReportId",
                table: "ProductBillTo",
                newName: "CustomerProductID");

            migrationBuilder.RenameIndex(
                name: "IX_ProductBillTo_UploadReportId",
                table: "ProductBillTo",
                newName: "IX_ProductBillTo_CustomerProductID");

            migrationBuilder.RenameColumn(
                name: "UploadReportId",
                table: "FinancialDistributorBillTo",
                newName: "CustomerProductID");

            migrationBuilder.RenameIndex(
                name: "IX_FinancialDistributorBillTo_UploadReportId",
                table: "FinancialDistributorBillTo",
                newName: "IX_FinancialDistributorBillTo_CustomerProductID");

            migrationBuilder.RenameColumn(
                name: "UploadReportId",
                table: "ContractBillTo",
                newName: "CustomerProductID");

            migrationBuilder.RenameIndex(
                name: "IX_ContractBillTo_UploadReportId",
                table: "ContractBillTo",
                newName: "IX_ContractBillTo_CustomerProductID");

            migrationBuilder.AlterColumn<string>(
                name: "Quantity",
                table: "ClientDetails",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK__Subscrip__C0232F32E532D6EA",
                table: "Subscription",
                column: "SubscriptionIdContractNumber");

            migrationBuilder.AddPrimaryKey(
                name: "PK__ProductS__C328B9AA1ED49E76",
                table: "ProductShipTo",
                column: "ProductShipToId");

            migrationBuilder.AddPrimaryKey(
                name: "PK__ProductB__80DA6E65BE201D66",
                table: "ProductBillTo",
                column: "ProductBillToId");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Financia__63805DD9CBF9988F",
                table: "FinancialDistributorBillTo",
                column: "FinancialDistributorBillToId");

            migrationBuilder.AddPrimaryKey(
                name: "PK__Contract__37B60BE45076D81A",
                table: "ContractBillTo",
                column: "ContractBillToId");

            migrationBuilder.CreateTable(
                name: "Address",
                columns: table => new
                {
                    AddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    City = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    State = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Street = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ZipPostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Address__091C2AFBE20A1E34", x => x.AddressId);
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
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Currency = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    InstalledBaseStatus = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime", nullable: true),
                    MaintenancePoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaintenanceSoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MonthlyCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    SoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TotalNetPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WebOrderId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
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

            migrationBuilder.AddForeignKey(
                name: "FK__ContractB__Custo__5BE2A6F2",
                table: "ContractBillTo",
                column: "CustomerProductID",
                principalTable: "CustomerProduct",
                principalColumn: "CustomerProductID");

            migrationBuilder.AddForeignKey(
                name: "FK__Financial__Custo__5EBF139D",
                table: "FinancialDistributorBillTo",
                column: "CustomerProductID",
                principalTable: "CustomerProduct",
                principalColumn: "CustomerProductID");

            migrationBuilder.AddForeignKey(
                name: "FK__ProductBi__Custo__619B8048",
                table: "ProductBillTo",
                column: "CustomerProductID",
                principalTable: "CustomerProduct",
                principalColumn: "CustomerProductID");

            migrationBuilder.AddForeignKey(
                name: "FK__ProductSh__Custo__6477ECF3",
                table: "ProductShipTo",
                column: "CustomerProductID",
                principalTable: "CustomerProduct",
                principalColumn: "CustomerProductID");

            migrationBuilder.AddForeignKey(
                name: "FK_Warranty_CustomerProduct",
                table: "Warranty",
                column: "CustomerProductID",
                principalTable: "CustomerProduct",
                principalColumn: "CustomerProductID");
        }
    }
}
