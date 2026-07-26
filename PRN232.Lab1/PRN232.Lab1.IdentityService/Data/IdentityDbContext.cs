using Microsoft.EntityFrameworkCore;
using PRN232.Lab1.IdentityService.Entities;

namespace PRN232.Lab1.IdentityService.Data
{
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.ToTable("User");
                entity.Property(e => e.Username).HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.PasswordHash).HasMaxLength(255).IsUnicode(false);
                entity.Property(e => e.Role).HasMaxLength(20).IsUnicode(false);
                entity.Property(e => e.RefreshToken).HasMaxLength(255).IsUnicode(false);
            });
        }
    }
}
