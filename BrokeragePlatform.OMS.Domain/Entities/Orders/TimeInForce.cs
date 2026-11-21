using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.Entities.Orders
{
    public enum TimeInForce
    {
        Day = 1, //سفارش تا پایان روز معاملاتی معتبر است 
        GTC = 2, //سفارش تا زمانی که خود سرمایه گزار لغو بکند یا طبق شرابط بازرا 
        IOC = 3,  //سفارش باید بلافاصله اجرا شود هر مقداری که قابل اجرا نباشد، لغو می‌شود.
    }
}
