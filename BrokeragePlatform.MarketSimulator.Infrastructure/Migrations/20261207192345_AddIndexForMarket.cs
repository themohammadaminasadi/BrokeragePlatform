using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexForMarket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Markets",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Markets_Code",
                table: "Markets",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Markets_Code",
                table: "Markets");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Markets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
