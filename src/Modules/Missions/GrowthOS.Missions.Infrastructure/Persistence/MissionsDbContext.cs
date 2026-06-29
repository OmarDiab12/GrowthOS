using GrowthOS.Missions.Domain;
using Microsoft.EntityFrameworkCore;

namespace GrowthOS.Missions.Infrastructure.Persistence;

public sealed class MissionsDbContext : DbContext
{
    public MissionsDbContext(DbContextOptions<MissionsDbContext> options)
        : base(options)
    {
    }

    public DbSet<FoundationProbe> FoundationProbes => Set<FoundationProbe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("mission");

        modelBuilder.Entity<FoundationProbe>(entity =>
        {
            entity.ToTable("FoundationProbes");
            entity.HasKey(probe => probe.Id);
            entity.Property(probe => probe.Message).HasMaxLength(200).IsRequired();
            entity.HasData(new FoundationProbe(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                "GrowthOS is running."));
        });
    }
}
