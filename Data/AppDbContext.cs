using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
namespace StudentManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; } // Added for authentication

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Use FIXED datetime values, not DateTime.UtcNow
            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Seed Students
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    Name = "John Doe",
                    Email = "john12@gmail.com",
                    Department = "Computer Science",
                    EnrollmentYear = 2020,
                    CreatedAt = fixedDate
                },
                new Student
                {
                    Id = 2,
                    Name = "Jane Smith",
                    Email = "smith19@gmail.com",
                    Department = "Electrical Engineering",
                    EnrollmentYear = 2022,
                    CreatedAt = fixedDate
                },
                new Student
                {
                    Id = 3,
                    Name = "Bob Johnson",
                    Email = "johnson11@gmail.com",
                    Department = "Mechanical Engineering",
                    EnrollmentYear = 2024,
                    CreatedAt = fixedDate
                }
            );

            // Seed Admin User (password: admin123)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@school.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), // Hashed password
                    Role = "Admin",
                    CreatedAt = fixedDate
                }
            );

            // Add unique constraints
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();
        }
    }
}



