using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace crews_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddBannerTypeToBanners : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BannerType",
                table: "Banners",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BannerType",
                table: "Banners");
        }
    }
}
