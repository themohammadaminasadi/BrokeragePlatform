using Microsoft.AspNetCore.SignalR.Client;

namespace BrokeragePlatform.Api.SignalR
{
    public class MarketHubConnection : BackgroundService
    {
        private readonly HubConnection _connection;

        public MarketHubConnection()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7063/hubs/market")
                .WithAutomaticReconnect()
                .Build();
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            await _connection.StartAsync(stoppingToken);

            Console.WriteLine("Connected to Market Simulator");

            await Task.Delay(
                Timeout.Infinite,
                stoppingToken
            );
        }

        public override async Task StopAsync(
            CancellationToken cancellationToken)
        {
            await _connection.StopAsync(cancellationToken);

            await base.StopAsync(cancellationToken);
        }
    }
}
