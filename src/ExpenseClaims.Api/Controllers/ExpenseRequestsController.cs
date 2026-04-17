using ExpenseClaims.Application.DTOs.ExpenseRequests;
using ExpenseClaims.Application.DTOs.Receipts;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseClaims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ExpenseRequestsController : ControllerBase
{
    private readonly IExpenseRequestService _expenseRequestService;
    private readonly IReceiptService _receiptService;

    public ExpenseRequestsController(IExpenseRequestService expenseRequestService, IReceiptService receiptService)
    {
        _expenseRequestService = expenseRequestService;
        _receiptService = receiptService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ExpenseRequestListItemDto>>> GetRequests(CancellationToken cancellationToken)
    {
        var items = await _expenseRequestService.GetAccessibleRequestsAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExpenseRequestDetailsDto>> GetRequest(Guid id, CancellationToken cancellationToken)
    {
        var item = await _expenseRequestService.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [Authorize(Roles = SystemRoles.Employee)]
    [HttpPost]
    public async Task<ActionResult<ExpenseRequestDetailsDto>> Create([FromBody] CreateExpenseRequestDto request, CancellationToken cancellationToken)
    {
        var item = await _expenseRequestService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetRequest), new { id = item.Id }, item);
    }

    [Authorize(Roles = SystemRoles.Employee)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ExpenseRequestDetailsDto>> Update(Guid id, [FromBody] UpdateExpenseRequestDto request, CancellationToken cancellationToken)
    {
        var item = await _expenseRequestService.UpdateAsync(id, request, cancellationToken);
        return Ok(item);
    }

    [Authorize(Roles = SystemRoles.Employee)]
    [HttpPost("{id:guid}/submit")]
    public async Task<ActionResult<ExpenseRequestDetailsDto>> Submit(Guid id, CancellationToken cancellationToken)
    {
        var item = await _expenseRequestService.SubmitAsync(id, cancellationToken);
        return Ok(item);
    }

    [Authorize(Roles = SystemRoles.Reviewer)]
    [HttpPost("{id:guid}/approve")]
    public async Task<ActionResult<ExpenseRequestDetailsDto>> Approve(Guid id, CancellationToken cancellationToken)
    {
        var item = await _expenseRequestService.ApproveAsync(id, cancellationToken);
        return Ok(item);
    }

    [Authorize(Roles = SystemRoles.Reviewer)]
    [HttpPost("{id:guid}/reject")]
    public async Task<ActionResult<ExpenseRequestDetailsDto>> Reject(Guid id, [FromBody] RejectExpenseRequestDto request, CancellationToken cancellationToken)
    {
        var item = await _expenseRequestService.RejectAsync(id, request, cancellationToken);
        return Ok(item);
    }

    [Authorize(Roles = SystemRoles.Accounting)]
    [HttpPost("{id:guid}/mark-paid")]
    public async Task<ActionResult<ExpenseRequestDetailsDto>> MarkPaid(Guid id, [FromBody] MarkPaidDto request, CancellationToken cancellationToken)
    {
        var item = await _expenseRequestService.MarkPaidAsync(id, request, cancellationToken);
        return Ok(item);
    }

    [Authorize(Roles = SystemRoles.Employee)]
    [HttpPost("{id:guid}/receipt")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<ReceiptDto>> UploadReceipt(Guid id, IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return BadRequest(new { message = "Datei ist erforderlich." });
        }

        await using var stream = file.OpenReadStream();
        var request = new UploadReceiptRequestDto
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            Content = stream
        };

        var receipt = await _receiptService.UploadAsync(id, request, cancellationToken);
        return Ok(receipt);
    }
}