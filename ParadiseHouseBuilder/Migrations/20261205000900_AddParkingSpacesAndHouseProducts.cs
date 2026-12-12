using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParadiseHouseBuilder.Migrations
{
    /// <summary>
    /// Adiciona Houses.ParkingSpaces (vagas de garagem) e Products.HouseId
    /// (liga cada produto à casa/apartamento em que ele está).
    /// </summary>
    public partial class AddParkingSpacesAndHouseProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParkingSpaces",
                table: "Houses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HouseId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_HouseId",
                table: "Products",
                column: "HouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Houses_HouseId",
                table: "Products",
                column: "HouseId",
                principalTable: "Houses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Houses_HouseId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_HouseId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "HouseId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ParkingSpaces",
                table: "Houses");
        }
    }
}
