using CodeFuelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFuelApi.Data;

public class CodeFuelDbContext : DbContext
{
    public CodeFuelDbContext(DbContextOptions<CodeFuelDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Lesson> Lessons => Set<Lesson>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<Course>()
            .HasIndex(course => course.Slug)
            .IsUnique();

        modelBuilder.Entity<Course>()
            .HasMany(course => course.Lessons)
            .WithOne(lesson => lesson.Course)
            .HasForeignKey(lesson => lesson.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasMany(user => user.Enrollments)
            .WithOne(enrollment => enrollment.User)
            .HasForeignKey(enrollment => enrollment.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Course>()
            .HasMany(course => course.Enrollments)
            .WithOne(enrollment => enrollment.Course)
            .HasForeignKey(enrollment => enrollment.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Enrollment>()
            .HasIndex(enrollment => new { enrollment.UserId, enrollment.CourseId })
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(user => user.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        modelBuilder.Entity<Course>()
            .Property(course => course.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        modelBuilder.Entity<Lesson>()
            .Property(lesson => lesson.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        modelBuilder.Entity<Enrollment>()
            .Property(enrollment => enrollment.EnrolledAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
