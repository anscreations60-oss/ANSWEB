using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheatreAds.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAdDurationSeconds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdDurationSeconds",
                table: "Enquiries",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdDurationSeconds",
                table: "Enquiries");
        }
    }
}
