namespace Interview.Domain.Entities;

public class User
{
    public Guid Id { get; set; }

    public string Username { get; set; } = default!;

    public string FullName { get; set; } = default!;

    public bool IsActive { get; set; }

    public ICollection<Document> CreatedDocuments { get; set; } = new List<Document>();

    public ICollection<Document> ApprovedDocuments { get; set; } = new List<Document>();

    public ICollection<UserPermission> Permissions { get; set; } = new List<UserPermission>();

    public ICollection<ApprovalLog> ApprovalLogs { get; set; } = new List<ApprovalLog>();
}
