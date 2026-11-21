using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Domain.Entities.Orders
{
    /// <summary>
    /// سفارش در چه وضعیتی هست ؟
    /// </summary>
    public enum OrderStatus
    {
        None = 0,
        Pending = 1, //سفارش در انتظار پردازش است   
        Open = 2, //سفارش ثبت شده است وسفارش در انتظار پیدا شدن مشتری است
        PartiallyFilled = 3, //بخشی از سفارش انجام شده است
        Filled = 4, //کل سفارش انجام شده است
        Cancllled = 5,  //سفارش لغو شده است
        Rejected = 6,   //سفارش پذیرفته نشده است
        SendingMatchine = 7,//سفارش در حال ارسال به سرویس تطبیق است
        PartiallyCancelled = 8 , //سفارش کنسل شده است ولی بخشی از آن انجام شده است
    }
}
