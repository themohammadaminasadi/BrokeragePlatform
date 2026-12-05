using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    /// <summary>
    /// پیدا کردن سفارش‌های قابل تطبیق 
    /// </summary>
    public class MatchingEngine
    {
        private readonly OrderBook _orderBook;
        private readonly List<Trade> _trades = new();

        public IReadOnlyCollection<Trade> Trades => _trades.AsReadOnly();

        public MatchingEngine(OrderBook orderBook)
        {
            _orderBook = orderBook;
        }


        public void Match()
        {
            while (true)
            {
                
                var bestBuyOrder = _orderBook.GetBestBuyOrder();
                var bestSellOrder = _orderBook.GetBestSellOrder();

                
                if (bestBuyOrder == null || bestSellOrder == null)
                    break;

                // 3. اگر قیمت خرید برای انجام معامله کافی نبود
                if (bestBuyOrder.Price < bestSellOrder.Price)
                    break;

                // 4. محاسبه تعداد قابل معامله
                var executionQuantity = Math.Min(
                    bestBuyOrder.RemainingQuantity,
                    bestSellOrder.RemainingQuantity);

                // 5. قیمت معامله برابر قیمت سفارش خرید است
                var executionPrice = bestBuyOrder.Price;

                // 6. ثبت مقدار انجام‌شده در هر دو سفارش
                bestBuyOrder.UpdateFilledQuantity(executionQuantity);
                bestSellOrder.UpdateFilledQuantity(executionQuantity);


                var trade = Trade.Create(
                 bestBuyOrder,
                 bestSellOrder,
                 executionPrice,
                 executionQuantity);

                // 8. اضافه کردن معامله به لیست معاملات
                _trades.Add(trade);

                // 7. حذف سفارش‌هایی که کاملاً انجام شده‌اند
                if (bestBuyOrder.RemainingQuantity == 0)
                    _orderBook.RemoveOrder(bestBuyOrder);

                if (bestSellOrder.RemainingQuantity == 0)
                    _orderBook.RemoveOrder(bestSellOrder);

            }


        }


        


    }
}
