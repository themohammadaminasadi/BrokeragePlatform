
using BrokeragePlatform.MarketSimulator.Infrastructure.BackgroundJobs.Jobs;
using Quartz;

namespace BrokeragePlatform.MarketSimulator.Api.Configurations
{
    public static class QuartzConfiguration
    {
        public static IServiceCollection AddQuartzConfiguration(
            this IServiceCollection services)
        {
            var timeZone =
                TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran");

            services.AddQuartz(options =>
            {
                // Generate Market Sessions Job
                var generateJobKey =
                    new JobKey("GenerateMarketSessionsJob");

                options.AddJob<GenerateMarketSessionsJob>(job =>
                    job.WithIdentity(generateJobKey));

                options.AddTrigger(trigger =>
                    trigger
                        .ForJob(generateJobKey)
                        .WithIdentity("GenerateMarketSessionsTrigger")
                        .WithCronSchedule(
                            "0 30 8 * * ?",
                            x => x.InTimeZone(timeZone)));

                // Open Market Job
                var openJobKey = new JobKey("OpenMarketJob");

                options.AddJob<OpenMarketJob>(job =>
                    job.WithIdentity(openJobKey));

                options.AddJob<OpenMarketJob>(job =>
                    job.WithIdentity(openJobKey)
                    .StoreDurably());


                //GeneratePricesAsync
                var GeneratePricesJobKey =
                    new JobKey("GeneratePriceJob");

                options.AddJob<GeneratePricesJob>(job =>
                    job.WithIdentity(GeneratePricesJobKey)
                    .StoreDurably());


            });

            services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true;
            });

            return services;
        }
    }
}
