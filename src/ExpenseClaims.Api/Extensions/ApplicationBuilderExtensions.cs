using ExpenseClaims.Api.Middleware;
using ExpenseClaims.Infrastructure.Persistence.Seed;

namespace ExpenseClaims.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseApiPipeline(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    public static async Task SeedDatabaseAsync(this IApplicationBuilder app)
    {
        await AppDbSeeder.SeedAsync(app.ApplicationServices);
    }
}