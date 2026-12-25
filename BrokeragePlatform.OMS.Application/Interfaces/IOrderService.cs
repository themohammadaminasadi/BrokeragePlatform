

using BrokeragePlatform.OMS.Application.Contract;
using BrokeragePlatform.OMS.Application.Dtos.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.Interfaces
{
    public interface IOrderService : ICustomService<Domain.Entities.Orders.Order, Guid>
    {
        Task<Domain.Entities.Orders.Order?> GetAsync(Guid id);
        Task<List<Domain.Entities.Orders.Order>> GetAllAsync();
        Task<Domain.Entities.Orders.Order> Cancel(Guid id);
        Task<Domain.Entities.Orders.Order> GetWithInvestorId(Guid investorId);        
    }
}
