
using BrokeragePlatform.Domain.ValueObjects;
using BrokeragePlatform.OMS.Application.Dtos.Order;
using BrokeragePlatform.OMS.Application.Interfaces;
using BrokeragePlatform.OMS.Domain.Entities.Orders;
using BrokeragePlatform.OMS.Domain.ValueObjects;
using BrokeragePlatform.OMS.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private AppllicationDbContext _context;

        public OrderService(AppllicationDbContext context)
        {
            _context = context;
        }


        

        public async Task<Guid> Add(OMS.Application.Dtos.AddOrderRequest item)
        {
            var NewOrder = Order.Create(item.InvestorId,
                item.TradingAccountId
                ,item.SymbolId
                ,item.Side
                ,OrderQuantity.Create(item.Quantity)
                , item.Price
                ,item.Type
                ,item.TimeInForce);
            _context.Orders.Add(NewOrder);

            //Change Status Order To SendingMatchine. 
            NewOrder.StartSending();

            await _context.SaveChangesAsync();

            return NewOrder.Id;
        }

        public Task<Guid> Add(Order item)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders.AsNoTracking().ToListAsync();
        }

        public Task<Order?> GetAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
