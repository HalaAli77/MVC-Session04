using GymSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<TrainerSession> TrainerSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Trainer>(entity =>
            {
                entity.Property(t => t.Name).HasMaxLength(50).IsRequired();
                entity.Property(t => t.Email).HasMaxLength(100).IsRequired();
                entity.Property(t => t.Phone).HasMaxLength(11).IsRequired();
                entity.HasIndex(t => t.Email).IsUnique();
                entity.HasIndex(t => t.Phone).IsUnique();
                entity.OwnsOne(t => t.Address);
                entity.HasMany(t => t.Sessions)
                      .WithOne(s => s.Trainer)
                      .HasForeignKey(s => s.TrainerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
