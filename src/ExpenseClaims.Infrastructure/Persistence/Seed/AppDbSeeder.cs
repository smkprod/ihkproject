using ExpenseClaims.Domain.Entities;
using ExpenseClaims.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExpenseClaims.Infrastructure.Persistence.Seed;

public static class AppDbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("AppDbSeeder");
        var dbContext = provider.GetRequiredService<AppDbContext>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();

        await dbContext.Database.EnsureCreatedAsync();

        foreach (var role in SystemRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var employeeUser = await EnsureUserAsync(userManager, "employee@remira.local", "Mitarbeiter Demo", "Employee123!", [SystemRoles.Employee]);
        var reviewerUser = await EnsureUserAsync(userManager, "reviewer@remira.local", "Pruefer Demo", "Reviewer123!", [SystemRoles.Reviewer]);
        var accountingUser = await EnsureUserAsync(userManager, "accounting@remira.local", "Buchhaltung Demo", "Accounting123!", [SystemRoles.Accounting]);
        await EnsureUserAsync(userManager, "admin@remira.local", "Administrator Demo", "Admin123!", [SystemRoles.Administrator]);

        if (!await dbContext.ExpenseRequests.AnyAsync())
        {
            var draftRequest = new ExpenseRequest
            {
                Title = "Taxi zum Bahnhof",
                Description = "Entwurf eines noch nicht eingereichten Antrags.",
                ExpenseDate = DateTime.UtcNow.Date.AddDays(-1),
                Amount = 24.30m,
                Currency = "EUR",
                Category = "Reise",
                Status = ExpenseRequestStatus.Draft,
                EmployeeId = employeeUser.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            };

            var waitingRequest = new ExpenseRequest
            {
                Title = "Parkgebuehr beim Kundentermin",
                Description = "Parkkosten waehrend eines Besuchs beim Projektpartner.",
                ExpenseDate = DateTime.UtcNow.Date.AddDays(-3),
                Amount = 12.00m,
                Currency = "EUR",
                Category = "Reise",
                Status = ExpenseRequestStatus.WaitingForReview,
                EmployeeId = employeeUser.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            };

            var approvedRequest = new ExpenseRequest
            {
                Title = "Kundenessen waehrend Workshop",
                Description = "Verpflegungskosten waehrend eines Vor-Ort-Workshops mit dem Projektteam des Kunden.",
                ExpenseDate = DateTime.UtcNow.Date.AddDays(-10),
                Amount = 48.50m,
                Currency = "EUR",
                Category = "Verpflegung",
                Status = ExpenseRequestStatus.Approved,
                EmployeeId = employeeUser.Id,
                ReviewerId = reviewerUser.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-9),
                UpdatedAt = DateTime.UtcNow.AddDays(-7)
            };

            var rejectedRequest = new ExpenseRequest
            {
                Title = "Hotel-Minibar",
                Description = "Versuch einer Erstattung fuer eine nicht erstattungsfaehige private Ausgabe.",
                ExpenseDate = DateTime.UtcNow.Date.AddDays(-6),
                Amount = 18.75m,
                Currency = "EUR",
                Category = "Reise",
                Status = ExpenseRequestStatus.Rejected,
                EmployeeId = employeeUser.Id,
                ReviewerId = reviewerUser.Id,
                RejectionReason = "Private Ausgaben sind nicht erstattungsfaehig.",
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-4)
            };

            var paidRequest = new ExpenseRequest
            {
                Title = "Bahnticket Stuttgart nach Dortmund",
                Description = "Dienstreise fuer einen internen Planungsworkshop.",
                ExpenseDate = DateTime.UtcNow.Date.AddDays(-20),
                Amount = 119.90m,
                Currency = "EUR",
                Category = "Reise",
                Status = ExpenseRequestStatus.Paid,
                EmployeeId = employeeUser.Id,
                ReviewerId = reviewerUser.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-19),
                UpdatedAt = DateTime.UtcNow.AddDays(-15)
            };

            paidRequest.PayoutRecords.Add(new PayoutRecord
            {
                ExpenseRequestId = paidRequest.Id,
                PaidAt = DateTime.UtcNow.AddDays(-14),
                PaidByUserId = accountingUser.Id,
                Comment = "Im April-Auszahlungsdurchlauf enthalten"
            });

            dbContext.ExpenseRequests.AddRange(draftRequest, waitingRequest, approvedRequest, rejectedRequest, paidRequest);
            await dbContext.SaveChangesAsync();
        }

        logger.LogInformation("Datenbank wurde erstellt und mit Demo-Daten befuellt.");
    }

    private static async Task<ApplicationUser> EnsureUserAsync(UserManager<ApplicationUser> userManager, string email, string fullName, string password, string[] roles)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await userManager.FindByEmailAsync(normalizedEmail);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = normalizedEmail,
                Email = normalizedEmail,
                FullName = fullName,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(x => x.Description)));
            }
        }

        var existingRoles = await userManager.GetRolesAsync(user);
        var missingRoles = roles.Except(existingRoles).ToArray();
        if (missingRoles.Length > 0)
        {
            var addRolesResult = await userManager.AddToRolesAsync(user, missingRoles);
            if (!addRolesResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", addRolesResult.Errors.Select(x => x.Description)));
            }
        }

        return user;
    }
}