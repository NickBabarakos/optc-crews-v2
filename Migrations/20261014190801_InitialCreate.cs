using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace crews_backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Banners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    BannerType = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    StartDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExclusiveChance = table.Column<decimal>(type: "numeric", nullable: false),
                    Gifts = table.Column<string>(type: "jsonb", nullable: true),
                    NewCharacterCount = table.Column<string>(type: "jsonb", nullable: false),
                    NewCharactersIds = table.Column<string>(type: "jsonb", nullable: false),
                    RecruitableChars = table.Column<string>(type: "jsonb", nullable: true),
                    Steps = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banners", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Characters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UnitType = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<List<string>>(type: "text[]", nullable: false),
                    Classes = table.Column<List<string>>(type: "text[]", nullable: false),
                    Stars = table.Column<string>(type: "text", nullable: false),
                    Cost = table.Column<int>(type: "integer", nullable: false),
                    MaxHP = table.Column<int>(type: "integer", nullable: false),
                    MaxATK = table.Column<int>(type: "integer", nullable: false),
                    MaxRCV = table.Column<int>(type: "integer", nullable: false),
                    PotentialAbilities = table.Column<List<string>>(type: "text[]", nullable: false),
                    HasLimitBreakPlus = table.Column<bool>(type: "boolean", nullable: false),
                    HasRumbleLimitBreakPlus = table.Column<bool>(type: "boolean", nullable: false),
                    Family = table.Column<string>(type: "jsonb", nullable: false),
                    Tags = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Characters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    Contents = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CharacterEvolutions",
                columns: table => new
                {
                    PreEvolutionId = table.Column<int>(type: "integer", nullable: false),
                    SuperEvolutionId = table.Column<int>(type: "integer", nullable: false),
                    Evolvers = table.Column<List<string>>(type: "text[]", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "ShopEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Shop = table.Column<string>(type: "text", nullable: false),
                    Currency = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    PurchaseLimit = table.Column<int>(type: "integer", nullable: true),
                    IsLimited = table.Column<bool>(type: "boolean", nullable: false),
                    EntryType = table.Column<string>(type: "text", nullable: false),
                    CharacterId = table.Column<int>(type: "integer", nullable: true),
                    ItemId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShopEntries_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShopEntries_GameItems_ItemId",
                        column: x => x.ItemId,
                        principalTable: "GameItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateIndex(
                name: "IX_ShopEntries_CharacterId",
                table: "ShopEntries",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopEntries_ItemId",
                table: "ShopEntries",
                column: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Banners");

            migrationBuilder.DropTable(
                name: "CharacterEvolutions");

            migrationBuilder.DropTable(
                name: "ShopEntries");

            migrationBuilder.DropTable(
                name: "Characters");

            migrationBuilder.DropTable(
                name: "GameItems");
        }
    }
}
