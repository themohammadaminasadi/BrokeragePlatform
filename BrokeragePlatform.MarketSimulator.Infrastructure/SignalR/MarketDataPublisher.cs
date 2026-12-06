using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.SignalR
{
    internal class MarketDataPublisher 
    {
        //private readonly ISymbolService _symbolService;
        //private readonly IHubContext<BrokeragePlatform.MarketSimulator.api> _hubContext;
        //public async Task PublishSymbolsSnapshotAsync(string connectionId)
        //{
        //    var symbols = await _symbolService.GetAllSymbolsAsync();

        //    await _hubContext.Clients.Client(connectionId)
        //        .SendAsync("ReceiveSymbolsSnapshot", symbols);
        //}
    }
}
