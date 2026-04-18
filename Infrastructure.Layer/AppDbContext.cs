using Domain.Layer.Models;
using Domain.Layer.Models.Domain.Layer.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Layer
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Datachip> Datachips { get; set; }
        public DbSet<DataComponent> DataComponents { get; set; }
        public DbSet<User> Users { get; set; }
        // This method tells EF Core how to map our classes to database tables
        // It runs once when the app starts up
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Calls the base DbContext setup first (always do this)
            base.OnModelCreating(modelBuilder);

            // Datachip owns one StorageCapacity, which means StorageCapacity's properties will be stored in the same table as Datachip
            modelBuilder.Entity<Datachip>().OwnsOne(d => d.StorageCapacity, sc =>
            {
                sc.Property(s => s.Amount).HasPrecision(18, 2);
            });

            // Configures the relationship between Datachip and DataComponent, avoid cascading deletes to prevent accidental data loss
            modelBuilder.Entity<Datachip>().HasOne(d => d.DataComponent)
            .WithMany(dc => dc.Datachips).HasForeignKey(d => d.DataComponentId)
            .OnDelete(DeleteBehavior.Restrict);

            // Scans this project for any extra table configuration files and applies them
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}

