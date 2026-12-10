using HealthGear.Application.Common.Interfaces;
using HealthGear.Authentication;
using HealthGear.Localization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace HealthGear.Extensions;

/// <summary>
/// Реєстрація служб шару Api.
/// </summary>
public static class ServiceCollectionExtensions
{
    private const string ApiVersion = "v1";
    private const string BearerSecurityScheme = "Bearer";

    /// <summary>
    /// Налаштовує дві схеми автентифікації: JWT для користувачів (за замовчуванням)
    /// і ключ доступу <c>X-Api-Key</c> для IoT-пристроїв.
    /// </summary>
    public static IServiceCollection AddAppAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException($"Configuration section '{JwtOptions.SectionName}' is missing.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Claim залишаються з короткими назвами (sub, role), як їх записує JwtAccessTokenIssuer.
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = JwtAccessTokenIssuer.CreateSigningKey(jwtOptions),
                    NameClaimType = AppClaimTypes.Name,
                    RoleClaimType = AppClaimTypes.Role,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
                options.Events = CreateLocalizedJwtEvents();
            })
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyDefaults.Scheme, configureOptions: null);

        services.AddAuthorization(options =>
        {
            // Маршрут без атрибутів доступу вимагає автентифікованого користувача;
            // відкриті маршрути явно позначаються [AllowAnonymous].
            options.FallbackPolicy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser()
                .Build();
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        return services;
    }

    /// <summary>
    /// Замінює порожні відповіді 401 і 403 схеми JWT на ProblemDetails мовою запиту.
    /// </summary>
    private static JwtBearerEvents CreateLocalizedJwtEvents()
    {
        return new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                var writer = context.HttpContext.RequestServices.GetRequiredService<LocalizedProblemWriter>();
                return writer.WriteAsync(
                    context.HttpContext,
                    StatusCodes.Status401Unauthorized,
                    ResourceKeys.Unauthorized,
                    writer.Localize(context.HttpContext, ResourceKeys.AuthenticationRequired));
            },
            OnForbidden = context =>
            {
                var writer = context.HttpContext.RequestServices.GetRequiredService<LocalizedProblemWriter>();
                return writer.WriteAsync(
                    context.HttpContext,
                    StatusCodes.Status403Forbidden,
                    ResourceKeys.Forbidden,
                    writer.Localize(context.HttpContext, ResourceKeys.AccessDenied));
            }
        };
    }

    /// <summary>
    /// Налаштовує генерування специфікації OpenAPI та Swagger UI,
    /// включно з полями для токена користувача та ключа доступу пристрою.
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

            options.AddSecurityDefinition(BearerSecurityScheme, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "User access token from POST /api/auth/login."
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
                [new OpenApiSecuritySchemeReference(BearerSecurityScheme, document)] = [],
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
