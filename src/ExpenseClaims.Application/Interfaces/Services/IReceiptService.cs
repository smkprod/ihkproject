using ExpenseClaims.Application.DTOs.ExpenseRequests;
using ExpenseClaims.Application.DTOs.Receipts;

namespace ExpenseClaims.Application.Interfaces.Services;

public interface IReceiptService
{
    Task<ReceiptDto> UploadAsync(Guid expenseRequestId, UploadReceiptRequestDto request, CancellationToken cancellationToken = default);
    Task<ReceiptDownloadDto> DownloadAsync(Guid receiptId, CancellationToken cancellationToken = default);
}