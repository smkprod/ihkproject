using ExpenseClaims.Domain.Common;

namespace ExpenseClaims.Domain.Entities;

public sealed class Receipt : BaseEntity
{
    public Guid ExpenseRequestId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    public string FilePath { get; set; } = string.Empty;

    public ExpenseRequest? ExpenseRequest { get; set; }
}