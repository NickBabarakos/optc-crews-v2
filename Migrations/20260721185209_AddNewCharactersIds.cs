using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace crews_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddNewCharactersIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NewCharactersIds",
                table: "Banners",
                type: "jsonb",
                nullable: false,
                defaultValue: "{}");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewCharactersIds",
                table: "Banners");
        }
    }
}
