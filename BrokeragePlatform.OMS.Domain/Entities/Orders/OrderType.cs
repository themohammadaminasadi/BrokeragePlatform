using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.Entities.Orders
{
    public enum OrderType
    {
        Limit = 1, //سفارش با قیمتی که خود سرمایه گزار مشخص کرده است
        Market = 2, //سفارش با بهترین قیمت توسط مارکت
    }
}
