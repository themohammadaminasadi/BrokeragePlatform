using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.BackgroundJobs.Jobs
{
    public class GenerateMarketSessionsJob : IJob
    {
        private readonly ILogger<GenerateMarketSessionsJob> _logger;
        private readonly IMarketService _marketService;
        

        public GenerateMarketSessionsJob(IMarketService marketService ,ILogger<GenerateMarketSessionsJob> logger)
        {
            _logger = logger;
            _marketService = marketService;
        }

        public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
            //Log in File 

            await _marketService.GenerateMarketSessionsAsync();
        }
    }
}
