using BrokeragePlatform.Application.Dtos.Order;
using BrokeragePlatform.Application.Interfaces.Order;
//using BrokeragePlatform.Domain.Entities.Orders;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Infrastructure.Orders
{
    internal class OrderService //: IOrderService
    {
        private readonly AppllicationDbContext _context;

        public OrderService(AppllicationDbContext context)
        {
            _context = context;
        }

        //public async Task<Guid> Add(Order item)
        //{
        //    if (item.Quantity <= 0)
        //    {
        //        throw new Exception("تعداد سهم نمیتواند کوچک تر از صفر باشد");
        //    }
        //    if (item.Price <= 0)
        //    {
        //        throw new Exception("قیمت سهم نمیتواند کوچک تر از صفر باشد");
        //    }
        //    if (item.InvestorId == Guid.Empty)
        //    {
        //        throw new Exception("شناسه ی سرمایه گذار نمیتواند خالی باشد");
        //    }
        //    if (item.SymbolId <= 0)
        //    {
        //        throw new Exception("شناسه سهم نمیتواند کوچک تر از صفر باشد");
        //    }
        //    var NewOrder = new Order(item.InvestorId, item.SymbolId, item.Side, item.Quantity, item.Price);

        //    _context.Orders.Add(NewOrder);  

        //    await _context.SaveChangesAsync();

        //    return NewOrder.Id;
        //}

        //public async Task<Guid> Add(AddOrderRequest item)
        //{
        //    var NewOrder = new Order(item.InvestorId, item.SymbolId, item.Side, item.Quantity, item.Price);
        //    _context.Orders.Add(NewOrder);

        //    await _context.SaveChangesAsync();

        //    return NewOrder.Id;
        //}

        //public Task<bool> Delete(int Guid)
        //{
        //    throw new NotImplementedException();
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
