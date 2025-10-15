using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RelationShip.Migrations
{
    /// <inheritdoc />
    public partial class ItemInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Invoices_InvoicesInvoice_Id",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_InvoicesInvoice_Id",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "InvoicesInvoice_Id",
                table: "Items");

            migrationBuilder.AddColumn<decimal>(
                name: "Item_Price",
                table: "Items",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Item_Id",
                table: "Invoices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_Item_Id",
                table: "Invoices",
                column: "Item_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Items_Item_Id",
                table: "Invoices",
                column: "Item_Id",
                principalTable: "Items",
                principalColumn: "Item_Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Items_Item_Id",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_Item_Id",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "Item_Price",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Item_Id",
                table: "Invoices");

            migrationBuilder.AddColumn<int>(
                name: "InvoicesInvoice_Id",
                table: "Items",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Items_InvoicesInvoice_Id",
                table: "Items",
                column: "InvoicesInvoice_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Invoices_InvoicesInvoice_Id",
                table: "Items",
                column: "InvoicesInvoice_Id",
                principalTable: "Invoices",
                principalColumn: "Invoice_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
