using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using crews_backend.Models.GeneralInfoStructures;

#nullable disable

namespace crews_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddCharacterEvolutionsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Evolution",
                table: "Characters");

            migrationBuilder.CreateTable(
                name: "CharacterEvolutions",
                columns: table => new
                {
                    PreEvolutionId = table.Column<int>(type: "integer", nullable: false),
                    SuperEvolutionId = table.Column<int>(type: "integer", nullable: false),
                    Evolvers = table.Column<List<string>>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacterEvolutions", x => new { x.PreEvolutionId, x.SuperEvolutionId });
                    table.ForeignKey(
                        name: "FK_CharacterEvolutions_Characters_PreEvolutionId",
                        column: x => x.PreEvolutionId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CharacterEvolutions_Characters_SuperEvolutionId",
                        column: x => x.SuperEvolutionId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CharacterEvolutions_PreEvolutionId",
                table: "CharacterEvolutions",
                column: "PreEvolutionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CharacterEvolutions_SuperEvolutionId",
                table: "CharacterEvolutions",
                column: "SuperEvolutionId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CharacterEvolutions");

            migrationBuilder.AddColumn<Evolution>(
                name: "Evolution",
                table: "Characters",
                type: "jsonb",
                nullable: true);
        }
    }
}
