using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using Quartz;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.BackgroundJobs.Jobs
{
    public class OpenMarketJob : IJob
    {
        private readonly IMarketService _marketService;

        public OpenMarketJob(IMarketService marketService)
        {
            _marketService = marketService;
        }

        public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
            await _marketService.OpenMarketAsync();
        }
    }
}
