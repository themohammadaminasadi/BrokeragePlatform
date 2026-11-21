using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices
{
    public interface ICalendarApiClient
    {
        public Task<string> GetYearCalenderAsync(int year);
    }
}
