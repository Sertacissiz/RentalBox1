using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentalBox1.Migrations
{
    /// <inheritdoc />
    public partial class AracSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Araclar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Araclar",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Araclar");
        }
    }
}
