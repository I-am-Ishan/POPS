using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace POPS.Scheduller
{
    public class DailySchedulerService : BackgroundService
    {
        private readonly IServiceProvider _provider;

        public DailySchedulerService(IServiceProvider provider)
        {
            _provider = provider;  
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;

                if (now.Hour == 0 && now.Minute == 0 && now.Second == 1)
                {
                    try
                    {
                        using (var scope = _provider.CreateScope())
                        {
                            var scheduler = scope.ServiceProvider.GetRequiredService<ScheduleEngine>(); 
                            await scheduler.GenerateDailySchedule(DateTime.Today); 
                        }

                        await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error generating schedule: " + ex.Message);
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
