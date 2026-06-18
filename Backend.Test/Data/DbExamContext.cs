using Backend.Test.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Test.Data;

public sealed class DbExamContext(DbContextOptions<DbExamContext> options) : DbContext(options)
{
    public DbSet<Person> People => Set<Person>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<ApprovalDocument> ApprovalDocuments => Set<ApprovalDocument>();
    public DbSet<ProfileRecord> ProfileRecords => Set<ProfileRecord>();
    public DbSet<QueueState> QueueStates => Set<QueueState>();
    public DbSet<QueueTicket> QueueTickets => Set<QueueTicket>();
    public DbSet<BarcodeProduct> BarcodeProducts => Set<BarcodeProduct>();
    public DbSet<QrProduct> QrProducts => Set<QrProduct>();
    public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();
    public DbSet<CommentEntry> CommentEntries => Set<CommentEntry>();
    public DbSet<QuizSubmission> QuizSubmissions => Set<QuizSubmission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QueueState>()
            .Property(state => state.RowVersion)
            .IsRowVersion();

        modelBuilder.Entity<QueueState>()
            .HasData(new QueueState { Id = 1, CurrentCode = "00", UpdatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<ApprovalDocument>()
            .HasData(
                new ApprovalDocument { Id = 1, Title = "Document 001", Status = ApprovalStatus.Pending, CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new ApprovalDocument { Id = 2, Title = "Document 002", Status = ApprovalStatus.Approved, Reason = "Initial mock approval", CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new ApprovalDocument { Id = 3, Title = "Document 003", Status = ApprovalStatus.Rejected, Reason = "Initial mock rejection", CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) });

    }
}
