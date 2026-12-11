using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

internal static class DatabaseSeeder
{
    public static async Task SeedAsync(EnergyMixDbContext dbContext, IPasswordHasher passwordHasher)
    {
        await dbContext.Database.MigrateAsync();

        var existingChargerNames = await dbContext.Chargers.Select(charger => charger.Name).ToListAsync();
        var chargers = new[]
        {
            new ChargerEntity { Id = Guid.NewGuid(), Name = "Charger 1", Location = "London, United Kingdom" },
            new ChargerEntity { Id = Guid.NewGuid(), Name = "Charger 2", Location = "Manchester, United Kingdom" },
            new ChargerEntity { Id = Guid.NewGuid(), Name = "Charger 3", Location = "Birmingham, United Kingdom" },
            new ChargerEntity { Id = Guid.NewGuid(), Name = "Charger 4", Location = "Glasgow, United Kingdom" },
            new ChargerEntity { Id = Guid.NewGuid(), Name = "Charger 5", Location = "Cardiff, United Kingdom" },
            new ChargerEntity { Id = Guid.NewGuid(), Name = "Charger 6", Location = "Edinburgh, United Kingdom" },
            new ChargerEntity { Id = Guid.NewGuid(), Name = "Charger 7", Location = "Bristol, United Kingdom" }
        };

        dbContext.Chargers.AddRange(chargers.Where(charger => !existingChargerNames.Contains(charger.Name)));

        if (!await dbContext.Users.AnyAsync(user => user.Username == "User"))
        {
            dbContext.Users.Add(new UserEntity { Id = Guid.NewGuid(), Username = "User", PasswordHash = passwordHasher.HashPassword("password") });
        }

        await dbContext.SaveChangesAsync();
    }
}
