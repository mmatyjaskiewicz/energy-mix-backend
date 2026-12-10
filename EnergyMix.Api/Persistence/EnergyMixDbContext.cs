using EnergyMix.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnergyMix.Api.Persistence;

public class EnergyMixDbContext(DbContextOptions<EnergyMixDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<ChargerEntity> Chargers => Set<ChargerEntity>();
    public DbSet<ReservationEntity> Reservations => Set<ReservationEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>().ToTable("users");
        modelBuilder.Entity<UserEntity>().HasIndex(user => user.Username).IsUnique();
        modelBuilder.Entity<ChargerEntity>().ToTable("chargers");

        var reservation = modelBuilder.Entity<ReservationEntity>();
        reservation.ToTable("reservations");
        reservation.HasOne<UserEntity>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Restrict);
        reservation.HasOne<ChargerEntity>().WithMany().HasForeignKey(item => item.ChargerId).OnDelete(DeleteBehavior.Restrict);
        reservation.HasIndex(item => new { item.ChargerId, item.StartsAtUtc });
    }
}
