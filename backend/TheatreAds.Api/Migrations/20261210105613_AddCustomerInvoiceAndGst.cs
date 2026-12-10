using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheatreAds.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerInvoiceAndGst : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GstCompanyName",
                table: "Customers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GstNumber",
                table: "Customers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceAddress",
                table: "Customers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GstCompanyName",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "GstNumber",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "InvoiceAddress",
                table: "Customers");
        }
    }
}
