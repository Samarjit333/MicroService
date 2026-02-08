using Microsoft.Extensions.Hosting;
using NotificationService.Repositories;
using NotificationService.Models;
using NotificationService.Services;

namespace NotificationService.Background
{
    public class NotificationProcessorHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NotificationProcessorHostedService> _logger;

        public NotificationProcessorHostedService(IServiceScopeFactory scopeFactory, ILogger<NotificationProcessorHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Notification processor started.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var repo = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
                    var dispatcher = scope.ServiceProvider.GetRequiredService<NotificationDispatcher>();

                    var pending = await repo.GetPendingAsync(50);
                    foreach (var n in pending)
                    {
                        try { await dispatcher.DispatchAsync(n, stoppingToken); }
                        catch (Exception ex) { _logger.LogError(ex, "Failed to dispatch notification {Id}", n.Id); }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Notification processor loop failed");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
