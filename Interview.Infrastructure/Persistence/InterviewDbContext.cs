using Interview.Domain.Entities;
using Interview.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Interview.Infrastructure.Persistence;

public class InterviewDbContext : DbContext
{
    public InterviewDbContext(DbContextOptions<InterviewDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Document> Documents => Set<Document>();

    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();

    public DbSet<ApprovalLog> ApprovalLogs => Set<ApprovalLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Username)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(200);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.DocumentNo)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Status)
                .IsRequired();

            entity.HasOne(e => e.CreatedUser)
                .WithMany(u => u.CreatedDocuments)
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ApprovedUser)
                .WithMany(u => u.ApprovedDocuments)
                .HasForeignKey(e => e.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserPermission>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.PermissionCode });

            entity.Property(e => e.PermissionCode)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(e => e.User)
                .WithMany(u => u.Permissions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ApprovalLog>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Action)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Remark)
                .HasMaxLength(500);

            entity.HasOne(e => e.Document)
                .WithMany(d => d.Logs)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany(u => u.ApprovalLogs)
                .HasForeignKey(e => e.ActionBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var adminUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var documentId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var createdDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<User>().HasData(new User
        {
            Id = adminUserId,
            Username = "admin",
            FullName = "Administrator",
            IsActive = true
        });

        modelBuilder.Entity<UserPermission>().HasData(new UserPermission
        {
            UserId = adminUserId,
            PermissionCode = "APPROVE_DOCUMENT"
        });

        modelBuilder.Entity<Document>().HasData(new Document
        {
            Id = documentId,
            DocumentNo = "DOC0001",
            Title = "Sample Document",
            Status = DocumentStatus.WaitingApprove,
            CreatedBy = adminUserId,
            CreatedDate = createdDate,
            ApprovedBy = null,
            ApprovedDate = null
        });
    }
}
