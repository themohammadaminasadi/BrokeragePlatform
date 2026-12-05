using BrokeragePlatform.MarketSimulator.Application.Dtos.Order;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppllicationDbContext _context;
        private readonly IOrderBookService _orderBookService;   

        public OrderService(AppllicationDbContext context, IOrderBookService orderBookService)
        {
            _context = context;
            _orderBookService = orderBookService;
        }

        public async Task<bool> Create(CreateOrderRequest dto)
        {
          var o =  Order.Create(dto.SymbolId,dto.MarketId,dto.Price,dto.Quantity,dto.TradingAccountId,dto.Side);
          _context.Orders.Add(o);
          
          var OrderBook = await _orderBookService.Get(dto.SymbolId, dto.MarketId);  


          if (OrderBook is null)
          {
                OrderBook = new OrderBook(dto.SymbolId, dto.MarketId);  
                await _orderBookService.Create(OrderBook);
          }

          OrderBook.AddOrder(o);

          _context.Orders.Add(o);

          var MatchineEngine = new MatchingEngine(OrderBook);

          MatchineEngine.Match();

            _context.Trades.AddRange(MatchineEngine.Trades);

          var Result =await _context.SaveChangesAsync();

          return Result > 0;
        }

        public async Task<bool> Cancel(int orderId)
        {
            var order = await GetAsync(orderId);
            
            if (order == null)
                return false;
            order.Cancel();
            _context.Orders.Update(order);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<Order> GetAsync(int orderId)
        {
            return await _context.Orders.FirstOrDefaultAsync(x=>x.Id == orderId) ?? throw new Exception("Order not found");  
        }

        public async Task<bool> UpdateStatus(int orderId, OrderStatus status)
        {
            var order = await GetAsync(orderId);
            if (order == null)
                return false;

            order.ChangeStatus(status);
            
            _context.Orders.Update(order);
            
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }   
    }
}
