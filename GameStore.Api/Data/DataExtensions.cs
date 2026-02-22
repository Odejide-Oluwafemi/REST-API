using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();

        dbContext.Database.Migrate();
    }

    public static void SeedData(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("localhost");

        builder.Services.AddSqlite<GameStoreContext>(
            connString,
            optionsAction: options =>
                options.UseSeeding(
                    (context, _) =>
                    {
                        if (!context.Set<Genre>().Any())
                        {
                            context
                                .Set<Genre>()
                                .AddRange(
                                    new Genre { Name = "Action" },
                                    new Genre { Name = "RPG" },
                                    new Genre { Name = "Sports" },
                                    new Genre { Name = "Platformer" }
                                );

                            context.SaveChanges();
                        }
                    }
                )
        );
    }
}
