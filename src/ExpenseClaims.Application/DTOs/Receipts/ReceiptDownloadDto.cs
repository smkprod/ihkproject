namespace ExpenseClaims.Application.DTOs.Receipts;

public sealed class ReceiptDownloadDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public Stream Content { get; set; } = Stream.Null;
}