using BrokeragePlatform.MarketSimulator.Application.Dtos.External;
using BrokeragePlatform.MarketSimulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces
{
    public interface ICalanderDayService
    {
        public Task<bool> Add(List<CalendarDay> dto);
    }
}
