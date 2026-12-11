using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace BrokeragePlatform.MarketSimulator.Api.Hubs
{
    public class MarketHub : Hub
    {
        private readonly IMarketDataPublisher _publisher;

        public MarketHub(IMarketDataPublisher marketDataPublisher)
        {
            _publisher = marketDataPublisher;
        }

        public override async Task OnConnectedAsync()
        {
            Console.WriteLine($"Investor Connected : {Context.ConnectionId}");

            await base.OnConnectedAsync();

            await _publisher.PublishSymbolsSnapshotAsync(Context.ConnectionId);

        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine($"Investor Disconnected : {Context.ConnectionId}");

            await base.OnDisconnectedAsync(exception);
        }
    }
}
