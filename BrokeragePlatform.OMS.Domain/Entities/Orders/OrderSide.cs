using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.Entities.Orders
{
    /// <summary>
    /// سفارش از چه نوعی هست خرید یا فروش ؟
    /// </summary>
    public enum OrderSide
    {
        Buy = 1,
        Sell = 2,   
    }
}
