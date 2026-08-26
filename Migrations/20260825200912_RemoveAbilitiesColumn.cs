using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace crews_backend.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAbilitiesColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Abilities",
                table: "Characters");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Abilities",
                table: "Characters",
                type: "jsonb",
                nullable: true);
        }
    }
}
