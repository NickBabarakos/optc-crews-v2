using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using crews_backend.Models.GeneralInfoStructures;
using crews_backend.Models.UnitStructures;

#nullable disable

namespace crews_backend.Migrations
{
    /// <inheritdoc />
    public partial class Initial_Complete_State : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShopItems");

            migrationBuilder.DropTable(
                name: "Characters");
        }
    }
}
