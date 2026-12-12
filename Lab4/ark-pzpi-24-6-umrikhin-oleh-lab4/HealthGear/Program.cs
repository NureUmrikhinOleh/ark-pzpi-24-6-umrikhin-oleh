using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using HealthGear.Application;
using HealthGear.BackgroundServices;
using HealthGear.Extensions;
using HealthGear.Infrastructure;
using HealthGear.Localization;
using HealthGear.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Перелічення передаються в JSON назвами, а не числами.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddProblemDetails();
builder.Services.AddAppLocalization();
builder.Services.AddSingleton<LocalizedProblemWriter>();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    // Помилки валідації моделі також повертаються мовою запиту.
    options.InvalidModelStateResponseFactory = context =>
    {
        var writer = context.HttpContext.RequestServices.GetRequiredService<LocalizedProblemWriter>();
        return new BadRequestObjectResult(writer.CreateValidation(context.HttpContext, context.ModelState));
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddAppAuthentication(builder.Configuration);
builder.Services.AddSwaggerDocumentation();

builder.Services.AddOptions<MonitoringOptions>()
    .Bind(builder.Configuration.GetSection(MonitoringOptions.SectionName))
    .ValidateDataAnnotations();
builder.Services.AddHostedService<ConnectivityMonitor>();

var app = builder.Build();

await app.MigrateDatabaseAsync();

app.UseExceptionHandler();

if (app.IsSwaggerEnabled())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
// Після автентифікації, щоб мову можна було взяти з профілю користувача в токені.
app.UseRequestLocalization();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
