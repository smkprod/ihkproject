namespace ExpenseClaims.Application.DTOs.Receipts;

public sealed class UploadReceiptRequestDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public Stream Content { get; set; } = Stream.Null;
}