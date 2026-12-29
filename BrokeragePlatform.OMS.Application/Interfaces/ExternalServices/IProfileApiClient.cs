using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.Interfaces.ExternalServices
{
    public interface IProfileApiClient
    {
        Task<bool> ReserveQuantity(Guid investorId, int symbolId, long amount);


    }
}
