using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrokeragePlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditTableSymbolInBrokeragePlatfromAddTwoFeild : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "Symbol",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "MarketSimulatorSymbolId",
                table: "Symbol",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "Symbol");

            migrationBuilder.DropColumn(
                name: "MarketSimulatorSymbolId",
                table: "Symbol");
        }
    }
}
