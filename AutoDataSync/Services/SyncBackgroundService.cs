using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDataSync.Services
{
    public class SyncBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SyncBackgroundService> _logger;
        private readonly TimeSpan _interval;

        public SyncBackgroundService(IServiceProvider serviceProvider, IConfiguration configuration, ILogger<SyncBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            var second = configuration.GetValue<int>("SyncSettings:IntervalSecond");
            _interval = TimeSpan.FromSeconds(second);
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Backgroud sync service started");

            using var timer = new PeriodicTimer(_interval);

            while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var syncService = scope.ServiceProvider.GetRequiredService<DataSyncService>();
                    await syncService.SyncAsync();
                }
                catch (OperationCanceledException)
                {

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred during data sync");
                }
            }
            _logger.LogInformation("Backgroud sync service stopping");
        }
    }
}
