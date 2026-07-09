using Interview.Domain.Enums;

namespace Interview.Domain.Entities;

public class Document
{
    public Guid Id { get; set; }

    public string DocumentNo { get; set; } = default!;

    public string Title { get; set; } = default!;

    public DocumentStatus Status { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public Guid? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public User CreatedUser { get; set; } = default!;

    public User? ApprovedUser { get; set; }

    public ICollection<ApprovalLog> Logs { get; set; } = new List<ApprovalLog>();
}
