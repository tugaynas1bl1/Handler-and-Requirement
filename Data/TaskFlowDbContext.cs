using Handler_and_Requirement_for_TaskStatus.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Handler_and_Requirement_for_TaskStatus.Data;

public class TaskFlowDbContext : IdentityDbContext<ApplicationUser>
{
    public TaskFlowDbContext(DbContextOptions options) : base(options)
    {
    }
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Project
        modelBuilder.Entity<Project>(
            entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(p => p.Description)
                    .IsRequired()
                    .HasMaxLength(1000);
                entity.Property(p => p.CreatedAt)
                    .IsRequired();
                entity.Property(p => p.OwnerId)
                    .IsRequired()
                    .HasMaxLength(450);
                entity.HasOne(p => p.Owner)
                    .WithMany()
                    .HasForeignKey(p => p.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            }
            );

        // TaskItem
        modelBuilder.Entity<TaskItem>(
            entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(t => t.Description)
                    .IsRequired()
                    .HasMaxLength(1000);
                entity.Property(t => t.CreatedAt)
                    .IsRequired();
                entity.Property(t => t.Status)
                    .IsRequired();
                entity.Property(t => t.Priority)
                    .IsRequired();

                entity.HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            }
            );

        // RefreshToken
        modelBuilder.Entity<RefreshToken>(
            entity =>
            {
                entity
                    .HasKey(e => e.Id);

                entity
                    .HasIndex(e => e.JwtId)
                    .IsUnique();

                entity
                    .Property(e => e.JwtId)
                    .IsRequired()
                    .HasMaxLength(64);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(450);

            });

        // ProjectMember
        modelBuilder.Entity<ProjectMember>(
            entity =>
            {
                entity.HasKey(e => new { e.ProjectId, e.UserId }); ;
                entity.HasOne(e => e.Project)
                    .WithMany(p => p.Members)
                    .HasForeignKey(e => e.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.User)
                    .WithMany(u => u.ProjectMemberships)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.Property(e => e.UserId).HasMaxLength(450);
            });
    }
}
