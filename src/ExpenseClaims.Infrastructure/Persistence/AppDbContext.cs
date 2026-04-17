using ExpenseClaims.Application.Interfaces.Persistence;
using ExpenseClaims.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpenseClaims.Infrastructure.Persistence;

public sealed class AppDbContext : IdentityDbContext<ApplicationUser>, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ExpenseRequest> ExpenseRequests => Set<ExpenseRequest>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<PayoutRecord> PayoutRecords => Set<PayoutRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ExpenseRequest>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.Currency).HasMaxLength(10).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(100);
            entity.Property(x => x.RejectionReason).HasMaxLength(500);
            entity.Property(x => x.Amount).HasColumnType("decimal(18,2)");

            entity.HasOne(x => x.Employee)
                .WithMany(x => x.ExpenseRequests)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Reviewer)
                .WithMany(x => x.ReviewedRequests)
                .HasForeignKey(x => x.ReviewerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Receipt>(entity =>
        {
            entity.Property(x => x.FileName).HasMaxLength(255).IsRequired();
            entity.Property(x => x.StoredFileName).HasMaxLength(255).IsRequired();
            entity.Property(x => x.ContentType).HasMaxLength(100).IsRequired();
            entity.Property(x => x.FilePath).HasMaxLength(500).IsRequired();

            entity.HasOne(x => x.ExpenseRequest)
                .WithOne(x => x.Receipt)
                .HasForeignKey<Receipt>(x => x.ExpenseRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<PayoutRecord>(entity =>
        {
            entity.Property(x => x.Comment).HasMaxLength(500);

            entity.HasOne(x => x.ExpenseRequest)
                .WithMany(x => x.PayoutRecords)
                .HasForeignKey(x => x.ExpenseRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.PaidByUser)
                .WithMany(x => x.ProcessedPayouts)
                .HasForeignKey(x => x.PaidByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}