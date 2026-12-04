using Quartz;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.Services
{
    public class MarketJobScheduler
    {
        private readonly ISchedulerFactory _schedulerFactory;

        public MarketJobScheduler(ISchedulerFactory schedulerFactory)
        {
            _schedulerFactory = schedulerFactory;
        }

        public async Task SchedulePricesJobAsync(int marketId)
        {
            var scheduler = await _schedulerFactory.GetScheduler();

            var jobKey = new JobKey("GeneratePricesJob");

            var triggerKey = new TriggerKey(
                $"GeneratePricesTrigger-{marketId}");

            //if (await scheduler.CheckExists(triggerKey))
            //    return;

            var trigger = TriggerBuilder.Create()
                .WithIdentity(triggerKey)
                .ForJob(jobKey)
                .UsingJobData("MarketId", marketId)
                .StartAt(DateTimeOffset.UtcNow)
                .WithSimpleSchedule(schedule =>
                    schedule
                        .WithInterval(TimeSpan.FromSeconds(5))
                        .RepeatForever())
                .Build();

            await scheduler.ScheduleJob(trigger);
        }
    }
}
