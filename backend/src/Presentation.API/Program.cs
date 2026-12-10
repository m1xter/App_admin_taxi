using System.Text.Json;
using System.Text.Json.Serialization;
using Core.Application.DependencyInjection;
using Infrastructure.DependencyInjection;
using Presentation.API.Middleware;
using Presentation.API.Swagger;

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

// CORS: solo el origen del frontend puede consumir la API desde el navegador.
var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? ["http://localhost:3000"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            // AllowAnyHeader solo cubre request headers; el frontend necesita Access-Control-Expose-Headers.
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

// Pipeline de middlewares personalizados (10). El orden importa.
// RequestLogging envuelve a ExceptionMiddleware para registrar el status HTTP final (p. ej. 404, no 200).
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ResponseTimeMiddleware>();
app.UseMiddleware<RequestCultureMiddleware>();
app.UseMiddleware<ApiVersionHeaderMiddleware>();
// CORS antes de middlewares que cortan el pipeline (503/429/415) para que el navegador reciba Access-Control-*.
app.UseCors("Frontend");
app.UseMiddleware<MaintenanceModeMiddleware>();
app.UseMiddleware<RateLimitingMiddleware>();
app.UseMiddleware<ContentTypeValidationMiddleware>();

// Da un cuerpo en español a los códigos de error que llegan sin contenido (404 de ruta, 405, etc.).
app.UseStatusCodePages(SpanishProblemResponses.WriteStatusCodeAsync);

if (app.Environment.IsDevelopment())
{
    app.UseTaxiAdminSwagger();
}

app.MapControllers();

await app.RunAsync();
