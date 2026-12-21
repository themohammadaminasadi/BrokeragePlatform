using BrokeragePlatform.MarketSimulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Contracts.Order
{
    public class SubmitOrderResponse
    {
        public Guid OrderId { get; set; }
        /// <summary>
        /// سفارش آیا توسط سامانه بورس پذیرفته شده است یا نه ؟ 
        /// </summary>
        public bool IsAccepted { get; set; }

        public string? Message { get; set; }
      
    }
}
