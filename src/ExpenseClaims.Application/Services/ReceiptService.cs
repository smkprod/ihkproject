using System.Net;
using ExpenseClaims.Application.DTOs.ExpenseRequests;
using ExpenseClaims.Application.DTOs.Receipts;
using ExpenseClaims.Application.Exceptions;
using ExpenseClaims.Application.Interfaces.Auth;
using ExpenseClaims.Application.Interfaces.Persistence;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Application.Interfaces.Storage;
using ExpenseClaims.Application.Options;
using ExpenseClaims.Domain.Entities;
using ExpenseClaims.Domain.Enums;
using ExpenseClaims.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ExpenseClaims.Application.Services;

public sealed class ReceiptService : IReceiptService
{
    private readonly IAppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorageService;
    private readonly FileStorageOptions _fileStorageOptions;

    public ReceiptService(
        IAppDbContext dbContext,
        ICurrentUserService currentUserService,
        IFileStorageService fileStorageService,
        IOptions<FileStorageOptions> fileStorageOptions)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _fileStorageService = fileStorageService;
        _fileStorageOptions = fileStorageOptions.Value;
    }

    public async Task<ReceiptDto> UploadAsync(Guid expenseRequestId, UploadReceiptRequestDto request, CancellationToken cancellationToken = default)
    {
        EnsureEmployee();
        ValidateFile(request);

        var expenseRequest = await _dbContext.ExpenseRequests
            .FirstOrDefaultAsync(x => x.Id == expenseRequestId, cancellationToken)
            ?? throw new AppException("Antrag wurde nicht gefunden.", (int)HttpStatusCode.NotFound);

        if (expenseRequest.EmployeeId != _currentUserService.UserId)
        {
            throw new AppException("Sie duerfen fuer diesen Antrag keinen Beleg hochladen.", (int)HttpStatusCode.Forbidden);
        }

        if (!ExpenseRequestRules.CanEdit(expenseRequest.Status))
        {
            throw new AppException("Belege koennen nur fuer Entwuerfe oder abgelehnte Antraege hochgeladen werden.", (int)HttpStatusCode.BadRequest);
        }

        var oldFilePaths = await _dbContext.Receipts
            .Where(x => x.ExpenseRequestId == expenseRequestId)
            .Select(x => x.FilePath)
            .ToListAsync(cancellationToken);

        var storedFile = await _fileStorageService.SaveAsync(request.Content, request.FileName, cancellationToken);
        Receipt receipt;

        try
        {
            await _dbContext.Receipts
                .Where(x => x.ExpenseRequestId == expenseRequestId)
                .ExecuteDeleteAsync(cancellationToken);

            receipt = new Receipt
            {
                ExpenseRequestId = expenseRequest.Id,
                FileName = request.FileName,
                StoredFileName = storedFile.StoredFileName,
                ContentType = request.ContentType,
                FileSize = request.FileSize,
                UploadDate = DateTime.UtcNow,
                FilePath = storedFile.RelativePath
            };

            _dbContext.Receipts.Add(receipt);
            expenseRequest.UpdatedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await _fileStorageService.DeleteAsync(storedFile.RelativePath, cancellationToken);
            throw;
        }

        foreach (var oldFilePath in oldFilePaths.Where(path => !string.IsNullOrWhiteSpace(path) && !string.Equals(path, storedFile.RelativePath, StringComparison.OrdinalIgnoreCase)))
        {
            await _fileStorageService.DeleteAsync(oldFilePath, cancellationToken);
        }

        return new ReceiptDto
        {
            Id = receipt.Id,
            FileName = receipt.FileName,
            ContentType = receipt.ContentType,
            FileSize = receipt.FileSize,
            UploadDate = receipt.UploadDate
        };
    }

    public async Task<ReceiptDownloadDto> DownloadAsync(Guid receiptId, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        var receipt = await _dbContext.Receipts
            .Include(x => x.ExpenseRequest)
            .FirstOrDefaultAsync(x => x.Id == receiptId, cancellationToken)
            ?? throw new AppException("Beleg wurde nicht gefunden.", (int)HttpStatusCode.NotFound);

        var request = receipt.ExpenseRequest ?? throw new AppException("Der Beleg ist keinem Antrag zugeordnet.", (int)HttpStatusCode.BadRequest);

        var canAccess =
            _currentUserService.IsInRole(SystemRoles.Administrator) ||
            (_currentUserService.IsInRole(SystemRoles.Employee) && request.EmployeeId == _currentUserService.UserId) ||
            (_currentUserService.IsInRole(SystemRoles.Reviewer) && request.Status != ExpenseRequestStatus.Draft) ||
            (_currentUserService.IsInRole(SystemRoles.Accounting) && request.Status is ExpenseRequestStatus.Approved or ExpenseRequestStatus.Paid);

        if (!canAccess)
        {
            throw new AppException("Sie duerfen diesen Beleg nicht herunterladen.", (int)HttpStatusCode.Forbidden);
        }

        var stream = await _fileStorageService.OpenReadAsync(receipt.FilePath, cancellationToken);

        return new ReceiptDownloadDto
        {
            FileName = receipt.FileName,
            ContentType = receipt.ContentType,
            Content = stream
        };
    }

    private void EnsureAuthenticated()
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.UserId))
        {
            throw new AppException("Authentifizierung ist erforderlich.", (int)HttpStatusCode.Unauthorized);
        }
    }

    private void EnsureEmployee()
    {
        EnsureAuthenticated();
        if (!_currentUserService.IsInRole(SystemRoles.Employee))
        {
            throw new AppException("Die Rolle Mitarbeiter ist erforderlich.", (int)HttpStatusCode.Forbidden);
        }
    }

    private void ValidateFile(UploadReceiptRequestDto request)
    {
        if (request.Content == Stream.Null || request.FileSize <= 0 || string.IsNullOrWhiteSpace(request.FileName))
        {
            throw new AppException("Es ist eine gueltige Belegdatei erforderlich.", (int)HttpStatusCode.BadRequest);
        }

        if (request.FileSize > _fileStorageOptions.MaxFileSizeBytes)
        {
            throw new AppException("Die hochgeladene Datei ueberschreitet die maximal erlaubte Dateigroesse.", (int)HttpStatusCode.BadRequest);
        }

        var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
        if (!_fileStorageOptions.AllowedExtensions.Contains(extension))
        {
            throw new AppException("Dieser Dateityp ist fuer den Upload nicht erlaubt.", (int)HttpStatusCode.BadRequest);
        }
    }
}