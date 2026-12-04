using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using Quartz;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.BackgroundJobs.Jobs
{
    public class GeneratePricesJob : IJob
    {
        private readonly ISymbolService _symbolService;

        public GeneratePricesJob(ISymbolService symbolService)
        {
            _symbolService = symbolService;
        }

        public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
           await _symbolService.GeneratePricesAsync();
        }
    }
}
