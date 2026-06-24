using Cyber_Shield_SA.Models;
using Microsoft.EntityFrameworkCore;

namespace Cyber_Shield_SA.Services
{
    public class TaskService
    {
        private readonly DatabaseService databaseService;

        public TaskService(DatabaseService databaseService)
        {
            this.databaseService = databaseService;
        }

        public async Task<List<CyberTask>> GetTasksAsync()
        {
            using CyberShieldDbContext context = databaseService.CreateContext();
            return await context.CyberTasks
                .OrderBy(task => task.IsCompleted)
                .ThenByDescending(task => task.CreatedAt)
                .ToListAsync();
        }

        public async Task AddTaskAsync(CyberTask task)
        {
            using CyberShieldDbContext context = databaseService.CreateContext();
            context.CyberTasks.Add(task);
            await context.SaveChangesAsync();
        }

        public async Task MarkCompletedAsync(int cyberTaskId)
        {
            using CyberShieldDbContext context = databaseService.CreateContext();
            CyberTask? task = await context.CyberTasks.FindAsync(cyberTaskId);
            if (task == null)
            {
                return;
            }

            task.IsCompleted = true;
            await context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int cyberTaskId)
        {
            using CyberShieldDbContext context = databaseService.CreateContext();
            CyberTask? task = await context.CyberTasks.FindAsync(cyberTaskId);
            if (task == null)
            {
                return;
            }

            context.CyberTasks.Remove(task);
            await context.SaveChangesAsync();
        }

        public async Task<List<CyberTask>> GetDueRemindersAsync(DateTime currentTime)
        {
            using CyberShieldDbContext context = databaseService.CreateContext();
            List<CyberTask> reminderTasks = await context.CyberTasks
                .Where(task => !task.IsCompleted && task.ReminderDateTime != null)
                .ToListAsync();

            return reminderTasks
                .Where(task => task.ReminderDateTime!.Value
                    .AddMinutes(-(task.ReminderMinutes ?? 0)) <= currentTime)
                .OrderBy(task => task.ReminderDateTime)
                .ToList();
        }
    }
}
