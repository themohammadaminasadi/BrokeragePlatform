using BrokeragePlatform.Application.Interfaces.Order;
//using BrokeragePlatform.Domain.Entities.Orders;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Services
{
    public class OrderService //: IOrderService
    {
        private AppllicationDbContext _context;

        public OrderService(AppllicationDbContext context)
        {
            _context = context;
        }

        //public async Task<Guid> Add(Order item)
        //{
        //    var Order = new Order(item.InvestorId,item.SymbolId,item.Side,
        //        item.Quantity,item.Price);

        //    _context.Orders.Add(Order);

        //    var Result = await _context.SaveChangesAsync();  

        //    return Order.Id;
        //}

        //public Task<bool> Delete(Guid id)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<List<Order>> GetAllAsync()
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<Order?> GetAsync(Guid id)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
