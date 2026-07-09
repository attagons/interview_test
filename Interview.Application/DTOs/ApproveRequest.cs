namespace Interview.Application.DTOs;

public class ApproveRequest
{
    public Guid UserId { get; set; }

    public string? Remark { get; set; }
}
