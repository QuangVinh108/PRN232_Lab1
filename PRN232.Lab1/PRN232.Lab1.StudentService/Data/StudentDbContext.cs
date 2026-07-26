using Microsoft.EntityFrameworkCore;
using PRN232.Lab1.StudentService.Entities;

namespace PRN232.Lab1.StudentService.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentId);
                entity.ToTable("Student");
                entity.Property(e => e.StudentCode)
                    .HasMaxLength(10)
                    .IsUnicode(false);
                entity.Property(e => e.DateOfBirth).HasColumnType("datetime");
                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.FullName).HasMaxLength(100);
            });
        }
    }
}
