using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentalBox1.Migrations
{
    /// <inheritdoc />
    public partial class KiralamaDurumuSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "KiralamaDurumlari",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "KiralamaDurumlari",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "KiralamaDurumlari");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "KiralamaDurumlari");
        }
    }
}
