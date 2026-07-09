using Interview.Application.DTOs;
using Interview.Application.Services;
using Interview.Domain.Entities;
using Interview.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Interview.Api.Controllers;

[ApiController]
[Route("documents")]
public class DocumentsController : ControllerBase
{
    private readonly InterviewDbContext _dbContext;
    private readonly IDocumentService _documentService;

    public DocumentsController(InterviewDbContext dbContext, IDocumentService documentService)
    {
        _dbContext = dbContext;
        _documentService = documentService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Document>> GetById(Guid id)
    {
        var document = await _dbContext.Documents.FindAsync(id);

        if (document is null)
        {
            return NotFound();
        }

        return Ok(document);
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApproveRequest request)
    {
        await _documentService.ApproveAsync(id, request);
        return Ok();
    }
}
