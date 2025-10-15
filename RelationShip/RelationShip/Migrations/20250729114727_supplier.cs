using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RelationShip.Migrations
{
    /// <inheritdoc />
    public partial class supplier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Sup_Id",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Suplairs",
                columns: table => new
                {
                    Sup_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sup_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sup_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sup_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sup_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sup_Commercialregister = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suplairs", x => x.Sup_Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Items_Sup_Id",
                table: "Items",
                column: "Sup_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Suplairs_Sup_Id",
                table: "Items",
                column: "Sup_Id",
                principalTable: "Suplairs",
                principalColumn: "Sup_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Suplairs_Sup_Id",
                table: "Items");

            migrationBuilder.DropTable(
                name: "Suplairs");

            migrationBuilder.DropIndex(
                name: "IX_Items_Sup_Id",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Sup_Id",
                table: "Items");
        }
    }
}
