using Microsoft.EntityFrameworkCore;

namespace Cyber_Shield_SA.Services
{
    public class DatabaseService
    {
        public CyberShieldDbContext CreateContext()
        {
            return new CyberShieldDbContext();
        }

        public async Task InitializeDatabaseAsync()
        {
            using CyberShieldDbContext context = CreateContext();
            IEnumerable<string> migrations = context.Database.GetMigrations();

            if (!migrations.Any())
            {
                throw new InvalidOperationException(
                    "No EF Core migration was found. Run Add-Migration InitialCreate and Update-Database in the Package Manager Console.");
            }

            await context.Database.MigrateAsync();
        }
    }
}
