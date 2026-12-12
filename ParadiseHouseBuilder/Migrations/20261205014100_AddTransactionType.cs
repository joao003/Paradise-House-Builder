using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParadiseHouseBuilder.Migrations
{
    /// <summary>
    /// Adiciona Houses.TransactionType ("compra" ou "aluguel").
    /// Casas que já existiam no banco ficam como "compra".
    /// </summary>
    public partial class AddTransactionType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TransactionType",
                table: "Houses",
                type: "longtext",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql(
                "UPDATE `Houses` SET `TransactionType` = 'compra' WHERE `TransactionType` = '';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransactionType",
                table: "Houses");
        }
    }
}
