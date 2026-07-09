using Interview.Application.DTOs;

namespace Interview.Application.Services;

public interface IDocumentService
{
    Task ApproveAsync(Guid documentId, ApproveRequest request);
}
