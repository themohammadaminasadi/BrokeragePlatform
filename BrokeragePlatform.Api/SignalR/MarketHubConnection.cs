using BrokeragePlatform.Contracts.MarketData;
using Microsoft.AspNetCore.SignalR.Client;

namespace BrokeragePlatform.Api.SignalR
{
    public class MarketHubConnection : BackgroundService
    {
        private readonly HubConnection _connection;

        public MarketHubConnection()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7063/hubs/market")
                .WithAutomaticReconnect()
                .Build();

            _connection.On<List<SymbolDto>>(
           "ReceiveSymbolsSnapshot",
           symbols =>
           {
               Console.WriteLine($"Received {symbols.Count} symbols");

               foreach (var symbol in symbols)
               {
                   Console.WriteLine(
                       $"{symbol.Code} - {symbol.Name} - {symbol.LastPrice}");
               }
           });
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
