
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

        public async Task<Guid> Add(Order item)
        {
            var NewOrder = Order.Create(item.InvestorId,
                 item.TradingAccountId
                 , item.SymbolId
                 , item.Side
                 , item.Quantity
                 , item.Price.Value
                 , item.OrderType
                 , item.TimeInForce);

            _context.Orders.Add(NewOrder);

            //Send Authomatic to Market Simulator Or Send Event . 
            //Change Status Order To SendingMatchine. 
            NewOrder.StartSending();

            await _context.SaveChangesAsync();

            return NewOrder.Id;
        }

        public async Task<Domain.Entities.Orders.Order> Cancel(Guid id)
        {
            var Order = await _context.Orders.FirstOrDefaultAsync(x => x.Id == id);

            Order.ChangeStatus(OrderStatus.Cancllled);

            var Result = await _context.SaveChangesAsync();

            //Send Event 

            if (Result > 0)
                return Order;

            return null;
        }

        public Task<bool> Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders.AsNoTracking().ToListAsync();
        }

        public async Task<Order?> GetAsync(Guid id)
        {
            return await _context.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
                ??throw new Exception("دیتای مورد نظر وجود ندارد");
        }

        public async Task<Order> GetWithInvestorId(Guid investorId)
        {
            return await _context.Orders.FirstOrDefaultAsync(x => x.InvestorId == investorId);
        }
    }
}
