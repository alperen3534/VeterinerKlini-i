using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinigi.Migrations
{
    /// <inheritdoc />
    public partial class VeterinerKullaniciIliskisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KullaniciId",
                table: "Veterinerler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Veterinerler_KullaniciId",
                table: "Veterinerler",
                column: "KullaniciId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Veterinerler_AspNetUsers_KullaniciId",
                table: "Veterinerler",
                column: "KullaniciId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Veterinerler_AspNetUsers_KullaniciId",
                table: "Veterinerler");

            migrationBuilder.DropIndex(
                name: "IX_Veterinerler_KullaniciId",
                table: "Veterinerler");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "Veterinerler");
        }
    }
}
