using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    /// <summary>
    /// نگهداری سفارش‌های خرید و فروش و مرتب‌سازی آن‌ها
    /// </summary>
    public class OrderBook
    {
        private readonly List<Order> _buyOrders = new();
        private readonly List<Order> _sellOrders = new();

        /// <summary>
        /// این صف خرید و فروش برای کدام نماد است ؟ 
        /// </summary>
        public int SymbolId { get;private set; }
        public int MarketId { get; private set; }



        public IReadOnlyCollection<Order> BuyOrders => _buyOrders;

        public IReadOnlyCollection<Order> SellOrders => _sellOrders;

        private OrderBook()
        {
            
        }

        public OrderBook(int symbolId, int marketId)
        {
            if (symbolId <= 0)
                throw new ArgumentException("شناسه ی نماد وجود ندارد");
            if (marketId <= 0)
                throw new ArgumentException("شناسه ی بازار وجود ندارد");
            SymbolId = symbolId;
            MarketId = marketId;
        }

        public void AddOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (order.SymbolId != SymbolId)
                throw new InvalidOperationException(
                    "Order symbol does not match OrderBook symbol.");

            if(order.MarketId != MarketId)
                throw new InvalidOperationException(
                    "Order market does not match OrderBook market.");   

            if (order.Status != OrderStatus.Open)
                throw new InvalidOperationException(
                    "Only open orders can be added.");

            if (order.Side == OrderSide.Buy)
            {
                _buyOrders.Add(order);
                SortBuyOrders();
            }
            else if (order.Side == OrderSide.Sell)
            {
                _sellOrders.Add(order);
                SortSellOrders();
            }
        }

        private void SortBuyOrders()
        {
            _buyOrders.Sort((x, y) =>
            {
                int priceComparison = y.Price.CompareTo(x.Price);

                if (priceComparison != 0)
                    return priceComparison;

                return x.CreatedAt.CompareTo(y.CreatedAt);
            });
        }

        public void RemoveOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (order.Side == OrderSide.Buy)
                _buyOrders.Remove(order);

            else if (order.Side == OrderSide.Sell)
                _sellOrders.Remove(order);
        }

        private void SortSellOrders()
        {
            _sellOrders.Sort((x, y) =>
            {
                int priceComparison = x.Price.CompareTo(y.Price);

                if (priceComparison != 0)
                    return priceComparison;

                return x.CreatedAt.CompareTo(y.CreatedAt);
            });
        }

        public Order GetBestBuyOrder()
        {
            return _buyOrders.FirstOrDefault();
        }


        public Order GetBestSellOrder()
        {
            return _sellOrders.FirstOrDefault();
        }

    }
}
