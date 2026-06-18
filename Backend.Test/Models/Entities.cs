namespace Backend.Test.Models;

public class Person
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public DateOnly BirthDate { get; set; }
    public int Age { get; set; }
    public required string Address { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AppUser
{
    public int Id { get; set; }
    public required string UserName { get; set; }
    public required string PasswordHash { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public enum ApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}

public class ApprovalDocument
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    public string? Reason { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DecidedAtUtc { get; set; }
}

public class ProfileRecord
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public DateOnly BirthDate { get; set; }
    public required string Occupation { get; set; }
    public required string ProfileBase64 { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class QueueState
{
    public int Id { get; set; }
    public required string CurrentCode { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public byte[] RowVersion { get; set; } = [];
}

public class QueueTicket
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class BarcodeProduct
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class QrProduct
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ExamQuestion
{
    public int Id { get; set; }
    public int Number { get; set; }
    public required string Text { get; set; }
    public required string CorrectChoiceKey { get; set; }
    public required string ChoicesJson { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class CommentEntry
{
    public int Id { get; set; }
    public required string DisplayName { get; set; }
    public required string Message { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class QuizSubmission
{
    public int Id { get; set; }
    public required string ExamineeName { get; set; }
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
