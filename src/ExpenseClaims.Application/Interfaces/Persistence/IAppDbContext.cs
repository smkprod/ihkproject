using ExpenseClaims.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseClaims.Application.Interfaces.Persistence;

public interface IAppDbContext
{
    DbSet<ApplicationUser> Users { get; }
    DbSet<ExpenseRequest> ExpenseRequests { get; }
    DbSet<Receipt> Receipts { get; }
    DbSet<PayoutRecord> PayoutRecords { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}