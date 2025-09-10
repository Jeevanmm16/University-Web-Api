using Microsoft.EntityFrameworkCore;
using UniversityApi.Models.Domain;

namespace UniversityApi.Data
{
    public class UniversityDbContext : DbContext
    {
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Course Configuration
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);

                entity.Property(c => c.CourseName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(c => c.CreatedDate)
                      .HasDefaultValueSql("GETUTCDATE()"); // Default current UTC date

                // One-to-Many (Course → Students)
                entity.HasMany(c => c.Students)
                      .WithOne(s => s.Course)
                      .HasForeignKey(s => s.CourseId)
                      .OnDelete(DeleteBehavior.Restrict); // If course deleted → students deleted
            });

            // Student Configuration
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.FirstName).IsRequired();
                entity.Property(s => s.LastName).IsRequired();
                entity.Property(s => s.Email).IsRequired();

                // Unique Email
                entity.HasIndex(s => s.Email).IsUnique();

                // Soft delete filter (exclude IsDeleted students automatically)
                entity.HasQueryFilter(s => !s.IsDeleted);
            });
        }
    }
}
