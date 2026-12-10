using EnergyMix.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnergyMix.Api.Persistence;

public class EnergyMixDbContext(DbContextOptions<EnergyMixDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>().ToTable("users");
        modelBuilder.Entity<UserEntity>().HasIndex(user => user.Username).IsUnique();
    }
}
