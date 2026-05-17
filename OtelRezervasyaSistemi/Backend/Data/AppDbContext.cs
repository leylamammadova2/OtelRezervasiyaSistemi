using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Otel> Oteller { get; set; }
    public DbSet<Otaq> Otaqlar { get; set; }
    public DbSet<Musteri> Musteriler { get; set; }
    public DbSet<Rezervasiya> Rezervasiyalar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Otel>()
            .HasMany(o => o.Otaqlar).WithOne(r => r.Otel)
            .HasForeignKey(r => r.OtelId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Otaq>()
            .HasMany(o => o.Rezervasiyalar).WithOne(r => r.Otaq)
            .HasForeignKey(r => r.OtaqId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Musteri>()
            .HasMany(m => m.Rezervasiyalar).WithOne(r => r.Musteri)
            .HasForeignKey(r => r.MusteriId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Otaq>().Property(o => o.QiymetPerGece).HasPrecision(10, 2);
        modelBuilder.Entity<Rezervasiya>().Property(r => r.UmumliQiymet).HasPrecision(10, 2);
    }
}
