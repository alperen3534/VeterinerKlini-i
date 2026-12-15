using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VeterinerKlinigi.Migrations
{
    /// <inheritdoc />
    public partial class KlinikCalismaSaatleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KlinikCalismaSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Gun = table.Column<int>(type: "INTEGER", nullable: false),
                    Acik = table.Column<bool>(type: "INTEGER", nullable: false),
                    BaslangicSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    BitisSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlinikCalismaSaatleri", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "KlinikCalismaSaatleri",
                columns: new[] { "Id", "Acik", "BaslangicSaati", "BitisSaati", "Gun" },
                values: new object[,]
                {
                    { 1, false, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 0 },
                    { 2, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 1 },
                    { 3, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 2 },
                    { 4, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 3 },
                    { 5, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 4 },
                    { 6, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 5 },
                    { 7, false, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KlinikCalismaSaatleri_Gun",
                table: "KlinikCalismaSaatleri",
                column: "Gun",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KlinikCalismaSaatleri");
        }
    }
}
