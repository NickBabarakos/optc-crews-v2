using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace crews_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddPotentialAbilitiesAndLimitBreakFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasLimitBreakPlus",
                table: "Characters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasRumbleLimitBreakPlus",
                table: "Characters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<List<string>>(
                name: "PotentialAbilities",
                table: "Characters",
                type: "text[]",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasLimitBreakPlus",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "HasRumbleLimitBreakPlus",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "PotentialAbilities",
                table: "Characters");
        }
    }
}
