using BrokeragePlatform.MarketSimulator.Application.Dtos.Order;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces
{
    public interface IOrderService
    {
        Task<bool> Create(CreateOrderRequest dto);

        Task<Order> GetAsync(int orderId);
    }
}
