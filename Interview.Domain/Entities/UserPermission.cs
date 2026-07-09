namespace Interview.Domain.Entities;

public class UserPermission
{
    public Guid UserId { get; set; }

    public string PermissionCode { get; set; } = default!;

    public User User { get; set; } = default!;
}
