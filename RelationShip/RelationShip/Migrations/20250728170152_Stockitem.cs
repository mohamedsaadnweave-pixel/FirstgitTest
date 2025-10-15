using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RelationShip.Migrations
{
    /// <inheritdoc />
    public partial class Stockitem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "stk_id",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Stocks",
                columns: table => new
                {
                    Stk_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Stock_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stocks", x => x.Stk_Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Items_stk_id",
                table: "Items",
                column: "stk_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Stocks_stk_id",
                table: "Items",
                column: "stk_id",
                principalTable: "Stocks",
                principalColumn: "Stk_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Stocks_stk_id",
                table: "Items");

            migrationBuilder.DropTable(
                name: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Items_stk_id",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "stk_id",
                table: "Items");
        }
    }
}
