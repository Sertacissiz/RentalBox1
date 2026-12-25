using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentalBox1.Migrations
{
    /// <inheritdoc />
    public partial class LookupTablolari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KasaTipiId",
                table: "Araclar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VitesTuruId",
                table: "Araclar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YakitTuruId",
                table: "Araclar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "KasaTipleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KasaTipleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VitesTurleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VitesTurleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "YakitTurleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YakitTurleri", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_KasaTipiId",
                table: "Araclar",
                column: "KasaTipiId");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_VitesTuruId",
                table: "Araclar",
                column: "VitesTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_YakitTuruId",
                table: "Araclar",
                column: "YakitTuruId");

            migrationBuilder.AddForeignKey(
                name: "FK_Araclar_KasaTipleri_KasaTipiId",
                table: "Araclar",
                column: "KasaTipiId",
                principalTable: "KasaTipleri",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Araclar_VitesTurleri_VitesTuruId",
                table: "Araclar",
                column: "VitesTuruId",
                principalTable: "VitesTurleri",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Araclar_YakitTurleri_YakitTuruId",
                table: "Araclar",
                column: "YakitTuruId",
                principalTable: "YakitTurleri",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_KasaTipleri_KasaTipiId",
                table: "Araclar");

            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_VitesTurleri_VitesTuruId",
                table: "Araclar");

            migrationBuilder.DropForeignKey(
                name: "FK_Araclar_YakitTurleri_YakitTuruId",
                table: "Araclar");

            migrationBuilder.DropTable(
                name: "KasaTipleri");

            migrationBuilder.DropTable(
                name: "VitesTurleri");

            migrationBuilder.DropTable(
                name: "YakitTurleri");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_KasaTipiId",
                table: "Araclar");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_VitesTuruId",
                table: "Araclar");

            migrationBuilder.DropIndex(
                name: "IX_Araclar_YakitTuruId",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "KasaTipiId",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "VitesTuruId",
                table: "Araclar");

            migrationBuilder.DropColumn(
                name: "YakitTuruId",
                table: "Araclar");
        }
    }
}
