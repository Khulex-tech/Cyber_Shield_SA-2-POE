using Cyber_Shield_SA.Models;
using Microsoft.EntityFrameworkCore;

namespace Cyber_Shield_SA.Services
{
    public class CyberShieldDbContext : DbContext
    {
        public const string ConnectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CyberShieldSADB;Integrated Security=True;TrustServerCertificate=True;";

        public DbSet<CyberTask> CyberTasks { get; set; } = null!;
        public DbSet<ActivityLogEntry> ActivityLogEntries { get; set; } = null!;
        public DbSet<QuizAttempt> QuizAttempts { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        // Package Manager Console commands:
        // Install-Package Microsoft.EntityFrameworkCore
        // Install-Package Microsoft.EntityFrameworkCore.Tools
        // Install-Package Microsoft.EntityFrameworkCore.SqlServer
        // Add-Migration InitialCreate
        // Update-Database
    }
}
