using Microsoft.EntityFrameworkCore;
using MVC.DataSeeding;

namespace MVC
{
    public static class ProgramExtentions
    {
        public static async Task<WebApplication> MigrateAndSeed(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if ((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, folderPath);

            return app;
        }
    }
}
