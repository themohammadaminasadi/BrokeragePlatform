using BrokeragePlatform.MarketSimulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Dtos.Order
{
    public class CreateOrderRequest
    {
        public int SymbolId { get;set;}
        public int MarketId { get; set;}
        public long Price { get; set;}
        public long Quantity { get; set;}
        public string NationalCode { get; set;}
        public int TradingAccountId { get;set;}
        public OrderSide Side { get; set;}
        public long FilledQuantity { get; set;}
        public DateTime CreatedAt { get; set;}
        public OrderStatus Status { get; set;}
    }
}
