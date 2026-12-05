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


        private Trade(int symbolId,int marketId,int buyOrderId,int sellOrderId,long executionPrice,long executionQuantity)
        {
            if (executionPrice <= 0)
                throw new ArgumentException("قیمت اجرا باید بزرگتر از صفر باشد.");

            if (executionQuantity <= 0)
                throw new ArgumentException("تعداد اجرا باید بزرگتر از صفر باشد.");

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
                throw new InvalidOperationException("side سفارش خرید باید Buy باشد.");

            if (sellOrder.Side != OrderSide.Sell)
                throw new InvalidOperationException("side سفارش فروش باید Sell باشد.");

            if (buyOrder.SymbolId != sellOrder.SymbolId ||
                buyOrder.MarketId != sellOrder.MarketId)
                throw new InvalidOperationException("نماد سفارش خرید و فروش باید یکسان باشد.");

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