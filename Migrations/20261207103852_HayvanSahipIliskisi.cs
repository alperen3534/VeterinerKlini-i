using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinigi.Migrations
{
    /// <inheritdoc />
    public partial class HayvanSahipIliskisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EvcilHayvanlar_SahipId",
                table: "EvcilHayvanlar",
                column: "SahipId");

            migrationBuilder.AddForeignKey(
                name: "FK_EvcilHayvanlar_AspNetUsers_SahipId",
                table: "EvcilHayvanlar",
                column: "SahipId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EvcilHayvanlar_AspNetUsers_SahipId",
                table: "EvcilHayvanlar");

            migrationBuilder.DropIndex(
                name: "IX_EvcilHayvanlar_SahipId",
                table: "EvcilHayvanlar");
        }
    }
}
