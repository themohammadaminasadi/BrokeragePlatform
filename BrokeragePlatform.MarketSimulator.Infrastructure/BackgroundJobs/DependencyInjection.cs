using BrokeragePlatform.MarketSimulator.Infrastructure.BackgroundJobs.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Infrastructure.BackgroundJobs
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBackgroundJobs(
       this IServiceCollection services)
        {
            services.AddQuartz(options =>
            {
                // یک جاب کی بساز 
                var jobKey = new JobKey("GenerateMarketSessions");

                // فقط برای این کلاس هست و یونیک هست 
                options.AddJob<GenerateMarketSessionsJob>(job =>
                {
                    job.WithIdentity(jobKey);
                });

                // کی قرار است این جاب اجرا شود ؟ 
                options.AddTrigger(trigger =>
                {
                    trigger
                        .ForJob(jobKey) // این تریگر برای این کلید جاب هست 
                        .WithIdentity("GenerateMarketSessions-Trigger")
                        .WithSimpleSchedule(schedule =>
                        {
                            schedule
                                .WithInterval(TimeSpan.FromSeconds(30)) 
                                .RepeatForever();
                            // هر سی ثانیه اجرا بکن
                        });
                });
            });

            services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true;
            });

            return services;
        }
    }
}
