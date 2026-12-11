using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend_asp_template.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_asp_template.Helpers.Extensions
{
    public class DataCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DataCleanupService> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);
        private readonly TimeSpan _maxAge = TimeSpan.FromMinutes(4);

        public DataCleanupService(IServiceProvider serviceProvider, ILogger<DataCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Expired Data Cleanup Service is starting.");

            stoppingToken.Register(() => _logger.LogInformation("Expired Data Cleanup Service is stopping."));

            using PeriodicTimer timer = new PeriodicTimer(_checkInterval);

            while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await CleanupVerificationEmailAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Expired Data Cleanup Service was cancelled during operation.");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing Expired Data Cleanup Service.");
                }
            }

            _logger.LogInformation("Expired Data Cleanup Service has stopped.");
        }

        private async Task CleanupVerificationEmailAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Expired Data Cleanup Service is working.");

            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var cutoffTime = DateTime.UtcNow - _maxAge;

                // Example: Cleaning up VerificationEmail entities
                // Adjust this query to target your specific table and 'CreatedAt' column
                var expiredEntries = await dbContext.VerificationEmails
                    .Where(e => e.CreatedAt < cutoffTime)
                    .ToListAsync(cancellationToken);

                if (expiredEntries.Any())
                {
                    dbContext.VerificationEmails.RemoveRange(expiredEntries);
                    int count = await dbContext.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("Deleted {Count} expired entries from VerificationEmail table.", count);
                }
                else
                {
                    _logger.LogInformation("No expired entries found in VerificationEmail table to delete.");
                }
            }
        }
    }
}