using PlatformService.Models;

namespace PlatformService.Data;

public static class PrepareDb
{
    public static async Task PreparePopulation(IApplicationBuilder app, bool isProd = false)
    {
        using (var serviceScope = app.ApplicationServices.CreateScope())
        {
            await SeedData(serviceScope.ServiceProvider.GetService<AppDbContext>(), isProd);
        }
    }

    private static async Task SeedData(AppDbContext context, bool isProd)
    {
        if (context == null)
            return;
        if(!context.Platforms.Any())
        {
            Console.WriteLine("Seeding Data...");
            context.Platforms.AddRange(
                new Platform { Name = "Dot Net", Publisher = "Microsoft", Cost = "Free" },
                new Platform { Name = "SQL Server Express", Publisher = "Microsoft", Cost = "Free" },
                new Platform { Name = "Kubernetes", Publisher = "Cloud Native Computing Foundation", Cost = "Free" }
            );
            await context.SaveChangesAsync();
        }
    }
}