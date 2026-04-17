using ExpenseClaims.Application.DTOs.Reports;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseClaims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = SystemRoles.Administrator + "," + SystemRoles.Accounting)]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("payout-summary")]
    public async Task<ActionResult<PayoutSummaryDto>> GetPayoutSummary([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken cancellationToken)
    {
        var summary = await _reportService.GetPayoutSummaryAsync(from, to, cancellationToken);
        return Ok(summary);
    }
}