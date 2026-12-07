using BrokeragePlatform.MarketSimulator.Api.Hubs;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Api.SignalR
{
    internal class MarketDataPublisher : IMarketDataPublisher
    {
        private readonly ISymbolService _symbolService;
        private readonly IHubContext<MarketHub> _hubContext;

        public MarketDataPublisher(ISymbolService symbolService, IHubContext<MarketHub> hubContext)
        {
            _symbolService = symbolService;
            _hubContext = hubContext;
        }

        
        public async Task PublishSymbolsSnapshotAsync(string connectionId)
        {
            var symbols = await _symbolService.GetAllAsync();

            Console.WriteLine($"Total Symbols: {symbols.Count}");


            await _hubContext.Clients.Client(connectionId)
                .SendAsync("ReceiveSymbolsSnapshot", symbols);
        }
    }
}
