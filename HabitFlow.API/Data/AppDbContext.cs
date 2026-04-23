using HabitFlow.API.Models;
using Microsoft.EntityFrameworkCore;
namespace HabitFlow.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitLog> HabitLogs => Set<HabitLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e => {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Role).HasDefaultValue("User");
        });

        modelBuilder.Entity<Habit>(e => {
            e.HasOne(h => h.User)
             .WithMany(u => u.Habits)
             .HasForeignKey(h => h.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HabitLog>(e => {
            e.HasOne(hl => hl.Habit)
             .WithMany(h => h.Logs)
             .HasForeignKey(hl => hl.HabitId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}