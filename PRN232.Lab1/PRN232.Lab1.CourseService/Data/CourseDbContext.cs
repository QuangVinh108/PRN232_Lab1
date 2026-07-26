using Microsoft.EntityFrameworkCore;
using PRN232.Lab1.CourseService.Entities;

namespace PRN232.Lab1.CourseService.Data
{
    public class CourseDbContext : DbContext
    {
        public CourseDbContext(DbContextOptions<CourseDbContext> options) : base(options)
        {
        }

        public virtual DbSet<Course> Courses { get; set; } = null!;
        public virtual DbSet<Enrollment> Enrollments { get; set; } = null!;
        public virtual DbSet<Semester> Semesters { get; set; } = null!;
        public virtual DbSet<Subject> Subjects { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.CourseId);
                entity.ToTable("Course");
                entity.Property(e => e.CourseName).HasMaxLength(100);
                entity.HasOne(d => d.Semester).WithMany(p => p.Courses)
                    .HasForeignKey(d => d.SemesterId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);
                entity.ToTable("Enrollment");
                entity.Property(e => e.EnrollDate).HasColumnType("datetime");
                entity.Property(e => e.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.HasOne(d => d.Course).WithMany(p => p.Enrollments)
                    .HasForeignKey(d => d.CourseId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<Semester>(entity =>
            {
                entity.HasKey(e => e.SemesterId);
                entity.ToTable("Semester");
                entity.Property(e => e.EndDate).HasColumnType("datetime");
                entity.Property(e => e.SemesterName).HasMaxLength(100);
                entity.Property(e => e.StartDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasKey(e => e.SubjectId);
                entity.ToTable("Subject");
                entity.Property(e => e.SubjectCode)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.SubjectName).HasMaxLength(100);
            });
        }
    }
}
