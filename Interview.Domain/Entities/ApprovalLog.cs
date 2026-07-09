namespace Interview.Domain.Entities;

public class ApprovalLog
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public string Action { get; set; } = default!;

    public Guid ActionBy { get; set; }

    public DateTime ActionDate { get; set; }

    public string? Remark { get; set; }

    public Document Document { get; set; } = default!;

    public User User { get; set; } = default!;
}
