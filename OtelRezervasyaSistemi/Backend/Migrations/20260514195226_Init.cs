using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false),
                    Soyad = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    SifreHash = table.Column<string>(type: "TEXT", nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", nullable: true),
                    QeydiyyatTarixi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Oteller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false),
                    Sehir = table.Column<string>(type: "TEXT", nullable: false),
                    Adres = table.Column<string>(type: "TEXT", nullable: false),
                    UlduzSayi = table.Column<int>(type: "INTEGER", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: true),
                    ShəkilUrl = table.Column<string>(type: "TEXT", nullable: true),
                    YaradilmaTarixi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oteller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Otaqlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OtelId = table.Column<int>(type: "INTEGER", nullable: false),
                    OtaqNomresi = table.Column<string>(type: "TEXT", nullable: false),
                    Tipi = table.Column<string>(type: "TEXT", nullable: false),
                    QiymetPerGece = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    NeferSayi = table.Column<int>(type: "INTEGER", nullable: false),
                    MovcudMu = table.Column<bool>(type: "INTEGER", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Otaqlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Otaqlar_Oteller_OtelId",
                        column: x => x.OtelId,
                        principalTable: "Oteller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rezervasiyalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false),
                    OtaqId = table.Column<int>(type: "INTEGER", nullable: false),
                    GirisTarixi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CixisTarixi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UmumliQiymet = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Qeyd = table.Column<string>(type: "TEXT", nullable: true),
                    YaradilmaTarixi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervasiyalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rezervasiyalar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rezervasiyalar_Otaqlar_OtaqId",
                        column: x => x.OtaqId,
                        principalTable: "Otaqlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Otaqlar_OtelId",
                table: "Otaqlar",
                column: "OtelId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasiyalar_MusteriId",
                table: "Rezervasiyalar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasiyalar_OtaqId",
                table: "Rezervasiyalar",
                column: "OtaqId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rezervasiyalar");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Otaqlar");

            migrationBuilder.DropTable(
                name: "Oteller");
        }
    }
}
