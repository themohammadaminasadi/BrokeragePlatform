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
        

        public GenerateMarketSessionsJob(ILogger<GenerateMarketSessionsJob> logger)
        {
            _logger = logger;
        }

        public ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
            "Generate Market Sessions Job executed at: {Time}",
            DateTime.Now);

            return ValueTask.CompletedTask;

            var CurrentDayOnly = DateOnly.MinValue;

            //IF Exsist MarketSession For Markets in CurrentDayOnly : Don't Create 

            //Create Market Session For ever Markets 

            //Execute This Job In 8 Am Every Day. 

            //IF Stop Job When Service Start up , background Job Must Be Execute This 
            //Market Session 
        }
    }
}
