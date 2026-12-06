using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.Interfaces
{
    public interface IMarketDataPublisher
    {
        Task PublishSymbolsSnapshotAsync(string connectionId);

    }
}
