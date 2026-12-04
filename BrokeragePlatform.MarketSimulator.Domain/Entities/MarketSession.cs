using BrokeragePlatform.MarketSimulator.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Domain.Entities
{
    public class MarketSession
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public DateOnly TradingDate { get; set; }
        /// <summary>
        /// ساعت رسمی باز شدن بازار
        /// </summary>
        public TimeOnly StartTime { get; set; }

        /// <summary>
        /// ساعت رسمی بسته شدن بازار
        /// </summary>
        public TimeOnly EndTime { get; set; }
        /// <summary>
        /// ساعت واقعی که بازار باز شد
        /// </summary>
        public TimeOnly Opend { get; set; }

        /// <summary>
        /// ساعت واقعی که بازار بسته شده است
        /// </summary>
        public TimeOnly Closed { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public MarketSessionStatus Status { get; set; }
        public Market Market { get; set; }
        internal MarketSession(
        DateOnly tradingDate,
        TimeOnly startTime,
        TimeOnly endTime)
        {
            if (endTime <= startTime)
                throw new DomainException(
                    "ساعت پایان جلسه باید بعد از ساعت شروع باشد");

            TradingDate = tradingDate;
            StartTime = startTime;
            EndTime = endTime;

            Status = MarketSessionStatus.Scheduled;
            CreatedAt = DateTime.UtcNow;
        }



        internal void Close(DateOnly date)
        {
            if (Status != MarketSessionStatus.Open)
                throw new DomainException("فقط جلسهٔ باز قابل بستن است");

            Status = MarketSessionStatus.Closed;
        }

        internal void Cancelled(DateOnly day)
        {
            Status = MarketSessionStatus.Cancelled;
        }

        internal void Suspended(DateOnly day)
        {
            Status = MarketSessionStatus.Suspended;
        }
    }
}
