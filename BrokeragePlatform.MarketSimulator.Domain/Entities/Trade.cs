using System;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    /// <summary>
    /// اطلاعات یک معامله انجام‌شده بین سفارش خرید و فروش
    /// </summary>
    public class Trade
    {
        public int Id { get; private set; }

        public int SymbolId { get; private set; }

        public int MarketId { get; private set; }

        public int BuyOrderId { get; private set; }

        public int SellOrderId { get; private set; }

        public long ExecutionPrice { get; private set; }

        public long ExecutionQuantity { get; private set; }

        public long TotalValue => ExecutionPrice * ExecutionQuantity;

        public DateTime ExecutedAt { get; private set; }


        private Trade()
        {
        }


        private Trade(
            int symbolId,
            int marketId,
            int buyOrderId,
            int sellOrderId,
            long executionPrice,
            long executionQuantity)
        {
            if (executionPrice <= 0)
                throw new ArgumentException("Execution price must be greater than zero.");

            if (executionQuantity <= 0)
                throw new ArgumentException("Execution quantity must be greater than zero.");

            SymbolId = symbolId;
            MarketId = marketId;
            BuyOrderId = buyOrderId;
            SellOrderId = sellOrderId;
            ExecutionPrice = executionPrice;
            ExecutionQuantity = executionQuantity;
            ExecutedAt = DateTime.UtcNow;
        }


        public static Trade Create(
            Order buyOrder,
            Order sellOrder,
            long executionPrice,
            long executionQuantity)
        {
            if (buyOrder == null)
                throw new ArgumentNullException(nameof(buyOrder));

            if (sellOrder == null)
                throw new ArgumentNullException(nameof(sellOrder));

            if (buyOrder.Side != OrderSide.Buy)
                throw new InvalidOperationException("First order must be a buy order.");

            if (sellOrder.Side != OrderSide.Sell)
                throw new InvalidOperationException("Second order must be a sell order.");

            if (buyOrder.SymbolId != sellOrder.SymbolId ||
                buyOrder.MarketId != sellOrder.MarketId)
                throw new InvalidOperationException("Orders must belong to the same symbol and market.");

            return new Trade(
                buyOrder.SymbolId,
                buyOrder.MarketId,
                buyOrder.Id,
                sellOrder.Id,
                executionPrice,
                executionQuantity);
        }
    }
}