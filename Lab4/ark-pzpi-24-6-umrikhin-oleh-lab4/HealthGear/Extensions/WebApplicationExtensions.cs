using HealthGear.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HealthGear.Extensions;

/// <summary>
/// Дії над застосунком під час запуску.
/// </summary>
public static class WebApplicationExtensions
{
    private const string MigrateOnStartupKey = "Database:MigrateOnStartup";
    private const string SwaggerEnabledKey = "Swagger:Enabled";
    private const int MigrationAttempts = 10;
    private static readonly TimeSpan MigrationRetryDelay = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Чи потрібно публікувати Swagger: завжди в Development, а в інших середовищах — за налаштуванням.
    /// </summary>
    public static bool IsSwaggerEnabled(this WebApplication app)
    {
        return app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>(SwaggerEnabledKey);
    }

    /// <summary>
    /// Застосовує міграції EF Core разом із початковими даними, якщо це ввімкнено налаштуванням
    /// <c>Database:MigrateOnStartup</c>. Використовується під час розгортання в контейнері,
    /// де база даних створюється разом із системою.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this WebApplication app, CancellationToken cancellationToken = default)
    {
        if (!app.Configuration.GetValue<bool>(MigrateOnStartupKey))
        {
            return;
        }

        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // SQL Server у сусідньому контейнері може ще завершувати запуск, тому підключення повторюється.
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await context.Database.MigrateAsync(cancellationToken);
                app.Logger.LogInformation("Database migrations applied");
                return;
            }
            catch (SqlException exception) when (attempt < MigrationAttempts)
            {
                app.Logger.LogWarning(
                    "Database is not available yet (attempt {Attempt} of {Total}): {Message}",
                    attempt,
                    MigrationAttempts,
                    exception.Message);
                await Task.Delay(MigrationRetryDelay, cancellationToken);
            }
        }
    }
}
