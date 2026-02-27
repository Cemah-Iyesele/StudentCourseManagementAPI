using Microsoft.EntityFrameworkCore;
using StudentCourseManagementAPI.Model;

namespace StudentCourseManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Students> Student { get; set; }
        public DbSet<Courses> Course { get; set; }
        public DbSet<StudentCourses> StudentCourse { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourses>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<StudentCourses>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourse)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentCourses>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourse)
                .HasForeignKey(sc => sc.CourseId);

            //modelBuilder.Entity<Students>()
            //    .HasOne(s => s.User)
            //    .WithOne(u => u.Student)
            //    .HasForeignKey<Students>(s => s.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Courses>()
                .HasOne(c => c.CreatedBy)
                .WithMany(u => u.Courses)
                .HasForeignKey(c => c.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentCourses>()
                .HasOne(sc => sc.AssignedBy)
                .WithMany()
                .HasForeignKey(sc => sc.AssignedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}