using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateMatchingEngine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "LastPrice",
                table: "Symbols",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "OrderBooks",
                columns: table => new
                {
                    SymbolId = table.Column<int>(type: "int", nullable: false),
                    MarketId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderBooks", x => new { x.MarketId, x.SymbolId });
                });

            migrationBuilder.CreateTable(
                name: "Trades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SymbolId = table.Column<int>(type: "int", nullable: false),
                    MarketId = table.Column<int>(type: "int", nullable: false),
                    BuyOrderId = table.Column<int>(type: "int", nullable: false),
                    SellOrderId = table.Column<int>(type: "int", nullable: false),
                    ExecutionPrice = table.Column<long>(type: "bigint", nullable: false),
                    ExecutionQuantity = table.Column<long>(type: "bigint", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SymbolId = table.Column<int>(type: "int", nullable: false),
                    MarketId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<long>(type: "bigint", nullable: false),
                    Quantity = table.Column<long>(type: "bigint", nullable: false),
                    NationalCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TradingAccountId = table.Column<int>(type: "int", nullable: false),
                    Side = table.Column<int>(type: "int", nullable: false),
                    FilledQuantity = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OrderBookMarketId = table.Column<int>(type: "int", nullable: true),
                    OrderBookMarketId1 = table.Column<int>(type: "int", nullable: true),
                    OrderBookSymbolId = table.Column<int>(type: "int", nullable: true),
                    OrderBookSymbolId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_OrderBooks_OrderBookMarketId1_OrderBookSymbolId1",
                        columns: x => new { x.OrderBookMarketId1, x.OrderBookSymbolId1 },
                        principalTable: "OrderBooks",
                        principalColumns: new[] { "MarketId", "SymbolId" });
                    table.ForeignKey(
                        name: "FK_Orders_OrderBooks_OrderBookMarketId_OrderBookSymbolId",
                        columns: x => new { x.OrderBookMarketId, x.OrderBookSymbolId },
                        principalTable: "OrderBooks",
                        principalColumns: new[] { "MarketId", "SymbolId" });
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderBookMarketId_OrderBookSymbolId",
                table: "Orders",
                columns: new[] { "OrderBookMarketId", "OrderBookSymbolId" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderBookMarketId1_OrderBookSymbolId1",
                table: "Orders",
                columns: new[] { "OrderBookMarketId1", "OrderBookSymbolId1" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Trades");

            migrationBuilder.DropTable(
                name: "OrderBooks");

            migrationBuilder.DropColumn(
                name: "LastPrice",
                table: "Symbols");
        }
    }
}
