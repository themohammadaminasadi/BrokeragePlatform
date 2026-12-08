using BrokeragePlatform.MarketSimulator.Application.Dtos.Order;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces
{
    public interface IOrderService
    {
        Task<bool> Create(Order item);

        Task<Order> GetAsync(int orderId);

        Task<bool> UpdateStatus(Order order, OrderStatus status);

        Task<bool> Cancel(Order order);
    }
}
