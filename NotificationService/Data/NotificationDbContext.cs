using Microsoft.EntityFrameworkCore;
using NotificationService.Models;

namespace NotificationService.Data
{
    public class NotificationDbContext : DbContext
    {
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options) { }

        public DbSet<Notification> Notifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Notification>()
                .Property(n => n.Body).HasMaxLength(4000);

            // index for pending notifications (fast lookup by background worker)
            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.Status, n.CreatedAt });
        }
    }
}
