using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientReport.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Billings_Addresses_BillToAddressId",
                table: "Billings");

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_Addresses_BillToAddressId",
                table: "Billings",
                column: "BillToAddressId",
                principalTable: "Addresses",
                principalColumn: "AddressId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Billings_Addresses_BillToAddressId",
                table: "Billings");

            migrationBuilder.AddForeignKey(
                name: "FK_Billings_Addresses_BillToAddressId",
                table: "Billings",
                column: "BillToAddressId",
                principalTable: "Addresses",
                principalColumn: "AddressId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
