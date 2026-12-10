using System.Text.Json;
using System.Text.Json.Serialization;
using Core.Application.DependencyInjection;
using FluentValidation.AspNetCore;
using Infrastructure.DependencyInjection;
using Presentation.API.Auth;
using Presentation.API.Middleware;
using Presentation.API.Swagger;

// Carga .env antes del host para que JwtSettings__* entren en IConfiguration.
LoadDotEnv();

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    // Las enumeraciones viajan como texto en camelCase (por ejemplo "underMaintenance").
    // allowIntegerValues: false evita que un entero fuera del enum (p. ej. 99) se acepte y persista.
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false)))
    // Los errores de validación de la solicitud se devuelven en español.
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = SpanishProblemResponses.InvalidModelState);

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddTaxiAdminSwagger();

// Caché en memoria acotada para el rate limiting (cada IP cuenta como Size = 1).
builder.Services.AddMemoryCache(options =>
{
    options.SizeLimit = builder.Configuration.GetValue("RateLimiting:MaxTrackedClients", 10_000);
    options.CompactionPercentage = 0.25;
});

// Registro de dependencias por capa.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddTaxiAdminJwtBearer(builder.Configuration);

// CORS: origen del frontend + credenciales (cookies HttpOnly).
var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? ["http://localhost:3000"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithExposedHeaders(
                CorrelationIdMiddleware.HeaderName,
                ResponseTimeMiddleware.HeaderName,
                ApiVersionHeaderMiddleware.HeaderName));
});

var app = builder.Build();

// Aplica migraciones y datos iniciales al arrancar cuando la configuración lo habilita.
if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    await app.Services.MigrateDatabaseAsync();
}

// Pipeline de middlewares personalizados. El orden importa.
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ResponseTimeMiddleware>();
app.UseMiddleware<RequestCultureMiddleware>();
app.UseMiddleware<ApiVersionHeaderMiddleware>();
app.UseCors("Frontend");
app.UseMiddleware<MaintenanceModeMiddleware>();
app.UseMiddleware<RateLimitingMiddleware>();
app.UseMiddleware<ContentTypeValidationMiddleware>();

app.UseStatusCodePages(SpanishProblemResponses.WriteStatusCodeAsync);

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

if (app.Environment.IsDevelopment())
{
    app.UseTaxiAdminSwagger();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();

static void LoadDotEnv()
{
    var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
    string? envPath = null;
    while (dir is not null)
    {
        var candidate = Path.Combine(dir.FullName, ".env");
        if (File.Exists(candidate))
        {
            envPath = candidate;
            break;
        }

        dir = dir.Parent;
    }

    if (envPath is null)
    {
        return;
    }

    foreach (var rawLine in File.ReadAllLines(envPath))
    {
        var line = rawLine.Trim();
        if (line.Length == 0 || line.StartsWith('#') || !line.Contains('='))
        {
            continue;
        }

        var separator = line.IndexOf('=');
        var key = line[..separator].Trim();
        var value = line[(separator + 1)..].Trim().Trim('"');
        if (key.Length == 0 || Environment.GetEnvironmentVariable(key) is { Length: > 0 })
        {
            continue;
        }

        Environment.SetEnvironmentVariable(key, value);
    }
}
