using HealthGear.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.OpenApi;

namespace HealthGear.Extensions;

/// <summary>
/// Реєстрація служб шару Api.
/// </summary>
public static class ServiceCollectionExtensions
{
    private const string ApiVersion = "v1";

    public static IServiceCollection AddApiKeyAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(ApiKeyDefaults.Scheme)
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyDefaults.Scheme, configureOptions: null);

        return services;
    }

    /// <summary>
    /// Налаштовує генерування специфікації OpenAPI та Swagger UI,
    /// включно з полем для введення ключа доступу пристрою.
    /// </summary>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(ApiVersion, new OpenApiInfo
            {
                Title = "HealthGear API",
                Version = ApiVersion,
                Description = "REST API of the software system for monitoring the state of electronic devices."
            });

            options.AddSecurityDefinition(ApiKeyDefaults.Scheme, new OpenApiSecurityScheme
            {
                Name = ApiKeyDefaults.HeaderName,
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Description = "Device access key. Required only for /api/telemetry endpoints."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(ApiKeyDefaults.Scheme, document)] = []
            });

            IncludeXmlComments(options);
        });

        return services;
    }

    private static void IncludeXmlComments(Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions options)
    {
        var documentationFiles = Directory.GetFiles(AppContext.BaseDirectory, "HealthGear*.xml");

        foreach (var file in documentationFiles)
        {
            options.IncludeXmlComments(file);
        }
    }
}
