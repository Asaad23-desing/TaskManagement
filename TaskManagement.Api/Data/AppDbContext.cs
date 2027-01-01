using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Lookup> Lookups { get; set; }

    public DbSet<TaskItem> Tasks { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configuration

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Username)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(x => x.HashedPassword)
                .IsRequired();

            entity.HasIndex(x => x.Username)
                .IsUnique();

            entity.HasIndex(x => x.Email)
                .IsUnique();
        });

        // Lookup Configuration

        modelBuilder.Entity<Lookup>(entity =>
        {
            entity.ToTable("Lookups");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(x => new
            {
                x.MajorCode,
                x.MinorCode
            }).IsUnique();
        });

        // TaskItem Configuration

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tasks");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Description)
                .IsRequired(false);

            entity.Property(x => x.FromDate)
                .IsRequired();

            entity.Property(x => x.ToDate)
                .IsRequired();

            entity.HasOne(x => x.User)
                .WithMany(x => x.Tasks)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Status)
                .WithMany()
                .HasForeignKey(x => x.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new
            {
                x.UserId,
                x.StatusId
            });
        });

        // Lookup Seed Data

        modelBuilder.Entity<Lookup>().HasData(
            new Lookup
            {
                Id = 1,
                MajorCode = 1,
                MinorCode = 0,
                Name = "Task Status"
            },
            new Lookup
            {
                Id = 2,
                MajorCode = 1,
                MinorCode = 1,
                Name = "Initiated"
            },
            new Lookup
            {
                Id = 3,
                MajorCode = 1,
                MinorCode = 2,
                Name = "In Progress"
            },
            new Lookup
            {
                Id = 4,
                MajorCode = 1,
                MinorCode = 3,
                Name = "Completed"
            },
            new Lookup
            {
                Id = 5,
                MajorCode = 1,
                MinorCode = 4,
                Name = "Cancelled"
            }
        );
    }
}