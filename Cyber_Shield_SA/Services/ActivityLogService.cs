using Cyber_Shield_SA.Models;
using Microsoft.EntityFrameworkCore;

namespace Cyber_Shield_SA.Services
{
    public class ActivityLogService
    {
        private readonly DatabaseService databaseService;

        public ActivityLogService(DatabaseService databaseService)
        {
            this.databaseService = databaseService;
        }

        // Adds a new activity log entry to the database
        public async Task AddLogAsync(string action, string details)
        {
            using CyberShieldDbContext context = databaseService.CreateContext();

            context.ActivityLogEntries.Add(new ActivityLogEntry
            {
                Action = action,
                Details = details,
                CreatedAt = DateTime.Now
            });

            await context.SaveChangesAsync();
        }

        // Gets all activity log entries from newest to oldest
        public async Task<List<ActivityLogEntry>> GetLogsAsync()
        {
            using CyberShieldDbContext context = databaseService.CreateContext();

            return await context.ActivityLogEntries
                .OrderByDescending(entry => entry.CreatedAt)
                .ToListAsync();
        }

        // Deletes all activity log entries from the database
        public async Task ClearLogsAsync()
        {
            using CyberShieldDbContext context = databaseService.CreateContext();

            List<ActivityLogEntry> logs = await context.ActivityLogEntries.ToListAsync();

            if (logs.Count == 0)
            {
                return;
            }

            context.ActivityLogEntries.RemoveRange(logs);

            await context.SaveChangesAsync();
        }
    }
}