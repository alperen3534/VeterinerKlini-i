using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinigi.Migrations
{
    /// <inheritdoc />
    public partial class MuayeneRandevuIliskisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RandevuId",
                table: "MuayeneKayitlari",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MuayeneKayitlari_RandevuId",
                table: "MuayeneKayitlari",
                column: "RandevuId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MuayeneKayitlari_Randevular_RandevuId",
                table: "MuayeneKayitlari",
                column: "RandevuId",
                principalTable: "Randevular",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MuayeneKayitlari_Randevular_RandevuId",
                table: "MuayeneKayitlari");

            migrationBuilder.DropIndex(
                name: "IX_MuayeneKayitlari_RandevuId",
                table: "MuayeneKayitlari");

            migrationBuilder.DropColumn(
                name: "RandevuId",
                table: "MuayeneKayitlari");
        }
    }
}
