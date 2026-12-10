using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheatreAds.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFormatSampleImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SampleImageUrl",
                table: "AdvertisingFormats",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SampleImageUrl",
                table: "AdvertisingFormats");
        }
    }
}
