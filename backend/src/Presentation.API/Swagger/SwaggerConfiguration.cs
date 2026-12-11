using System.Reflection;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Presentation.API.Middleware;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Presentation.API.Swagger;

/// <summary>
/// Registro y opciones de Swagger/OpenAPI: metadatos, XML, etiquetas, esquemas de error
/// y cabeceras comunes expuestas por los middlewares.
/// </summary>
public static class SwaggerConfiguration
{
    /// <summary>Registra SwaggerGen con documentación detallada de la API.</summary>
    public static IServiceCollection AddTaxiAdminSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Taxi Admin API",
                Version = "v1",
                Description = """
                    API de gestión de flota, socios, conductores y cobranza multi-moneda
                    para líneas de taxi (Frontera / RUTA).

                    <details><summary><b>Autenticación</b></summary>

                    `POST /api/auth/login` fija cookies **HttpOnly** (`taxi_access`, `taxi_refresh`) con SameSite=Strict.
                    También puede enviar `Authorization: Bearer` si la cookie no está presente.
                    Refresh: `POST /api/auth/refresh`. Logout: `POST /api/auth/logout`.
                    Claims del access token: `sub`, `role`, `exp` (RS256).
                    </details>

                    <details><summary><b>Formato de errores</b></summary>

                    Todos los errores siguen **RFC 7807** (`application/problem+json`) con mensajes en español:
                    - `400` regla de negocio o datos inválidos
                    - `401` sin token o token inválido / credenciales incorrectas
                    - `403` rol sin permiso (p. ej. Employee en mutaciones)
                    - `404` recurso o ruta inexistente
                    - `409` conflicto de concurrencia (`xmin`)
                    - `415` Content-Type no soportado
                    - `429` límite de tasa excedido
                    - `503` modo mantenimiento
                    - `500` error interno (detalle genérico)
                    </details>

                    <details><summary><b>Cabeceras de respuesta y enumeraciones</b></summary>

                    - `X-Correlation-Id`: identificador de la solicitud
                    - `X-Response-Time-Ms`: duración en milisegundos
                    - `X-Api-Version`: versión publicada de la API
                    - Las enumeraciones viajan como **texto camelCase** (por ejemplo `underMaintenance`), no como enteros.
                    </details>
                    """,
                Contact = new OpenApiContact
                {
                    Name = "Taxi Admin",
                    Email = "soporte@taxiadmin.local"
                },
                License = new OpenApiLicense
                {
                    Name = "Uso interno del proyecto"
                }
            });

            options.TagActionsBy(api =>
            {
                if (api.GroupName is { Length: > 0 } group)
                {
                    return [group];
                }

                var controller = api.ActionDescriptor.RouteValues.TryGetValue("controller", out var name)
                    ? name
                    : "Otros";

                return [controller ?? "Otros"];
            });

            options.OrderActionsBy(api => $"{api.ActionDescriptor.RouteValues["controller"]}_{api.HttpMethod}_{api.RelativePath}");

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            }

            options.SupportNonNullableReferenceTypes();
            options.DescribeAllParametersInCamelCase();
            options.UseInlineDefinitionsForEnums();

            options.SchemaFilter<EnumSchemaFilter>();
            options.OperationFilter<ProblemDetailsOperationFilter>();
            options.OperationFilter<ResponseHeadersOperationFilter>();
            options.DocumentFilter<TagDescriptionsDocumentFilter>();

            options.MapType<DateOnly>(() => new OpenApiSchema
            {
                Type = "string",
                Format = "date",
                Example = new OpenApiString("2026-12-09")
            });

            options.MapType<DateTime>(() => new OpenApiSchema
            {
                Type = "string",
                Format = "date-time",
                Example = new OpenApiString("2026-12-09T19:00:00Z")
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT RS256. Ejemplo: `Bearer eyJhbGciOiJSUzI1NiIs...`"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    /// <summary>Activa el endpoint OpenAPI y la UI de Swagger.</summary>
    public static WebApplication UseTaxiAdminSwagger(this WebApplication app)
    {
        app.UseSwagger(options =>
        {
            options.RouteTemplate = "swagger/{documentName}/swagger.json";
        });

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Taxi Admin API v1");
            options.DocumentTitle = "Taxi Admin API — Swagger";
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
            options.HeadContent = """
                <style>
                  .swagger-ui .topbar { background: #111827; }
                  .swagger-ui .info { margin: 24px 0 12px; }
                  .swagger-ui .info .title { font-size: 28px; }
                  .swagger-ui .info details { margin: 6px 0; padding: 8px 12px; background: #f3f4f6; border-radius: 6px; }
                  .swagger-ui .info summary { cursor: pointer; }
                  .swagger-ui .opblock-tag { font-size: 20px; }
                  .swagger-ui .markdown code,
                  .swagger-ui .markdown p code,
                  .swagger-ui .markdown li code,
                  .swagger-ui .renderedMarkdown code,
                  .swagger-ui .renderedMarkdown p code,
                  .swagger-ui .renderedMarkdown li code {
                    color: #1f2937 !important;
                    background: #e5e7eb !important;
                    font-weight: 500 !important;
                    padding: 1px 5px !important;
                    border-radius: 4px !important;
                  }
                </style>
                """;
            options.RoutePrefix = "swagger";
            options.DisplayRequestDuration();
            options.EnableDeepLinking();
            options.EnableFilter();
            options.EnableTryItOutByDefault();
            options.DefaultModelsExpandDepth(2);
            options.DefaultModelExpandDepth(2);
            // Envía cookies HttpOnly tras login en Try it out.
            options.UseRequestInterceptor("function (req) { req.credentials = 'include'; return req; }");
        });

        return app;
    }
}

/// <summary>Describe las etiquetas del documento OpenAPI.</summary>
internal sealed class TagDescriptionsDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        swaggerDoc.Tags =
        [
            new OpenApiTag
            {
                Name = "Auth",
                Description = "Login/refresh/logout con cookies HttpOnly (RS256 + Argon2id). Seed: admin@taxiadmin.local / Admin123! y employee@taxiadmin.local / Employee123!."
            },
            new OpenApiTag
            {
                Name = "Health",
                Description = "Salud de la API y de la conexión con PostgreSQL. Usado por Docker healthcheck y el frontend. Público (AllowAnonymous)."
            },
            new OpenApiTag
            {
                Name = "Vehicles",
                Description = "Consulta y cambio de estado operativo de las unidades. Lectura: autenticado. PATCH status: solo Admin."
            },
            new OpenApiTag
            {
                Name = "People",
                Description = "Socios, conductores y personas con rol combinado, con datos documentales. Requiere JWT."
            },
            new OpenApiTag
            {
                Name = "Fees",
                Description = "Cuotas y cobros paginados, con filtros por estado y unidad. Requiere JWT."
            }
        ];
    }
}

/// <summary>Documenta valores posibles de los enums como lista en la descripción del esquema.</summary>
internal sealed class EnumSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (!context.Type.IsEnum)
        {
            return;
        }

        var names = Enum.GetNames(context.Type)
            .Select(name => char.ToLowerInvariant(name[0]) + name[1..]);

        schema.Description = string.IsNullOrWhiteSpace(schema.Description)
            ? $"Valores: {string.Join(", ", names)}"
            : $"{schema.Description} Valores: {string.Join(", ", names)}";
    }
}

/// <summary>Añade respuestas de error RFC 7807 comunes a cada operación.</summary>
internal sealed class ProblemDetailsOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Responses.TryAdd("400", Problem(
            "Solicitud incorrecta o regla de negocio violada.",
            "Operación no permitida",
            "La transición de estado no es válida para esta unidad."));
        operation.Responses.TryAdd("404", Problem(
            "Recurso o ruta no encontrada.",
            "Recurso no encontrado",
            "No se encontró la unidad solicitada."));
        operation.Responses.TryAdd("409", Problem(
            "Conflicto de concurrencia optimista.",
            "Conflicto de concurrencia",
            "El registro fue modificado por otra operación. Consulte de nuevo e intente otra vez."));
        operation.Responses.TryAdd("415", Problem(
            "Content-Type distinto de application/json en solicitudes con cuerpo.",
            "Tipo de contenido no soportado",
            "Las solicitudes con cuerpo deben usar Content-Type: application/json."));
        operation.Responses.TryAdd("429", Problem(
            "Se excedió el límite de solicitudes por IP.",
            "Demasiadas solicitudes",
            "Se excedió el límite de solicitudes. Espere un momento e intente de nuevo."));
        operation.Responses.TryAdd("500", Problem(
            "Error interno no controlado.",
            "Error interno del servidor",
            "Ocurrió un error inesperado. Intente nuevamente más tarde."));
        operation.Responses.TryAdd("503", Problem(
            "API en modo mantenimiento.",
            "Servicio en mantenimiento",
            "La API está en mantenimiento. Intente nuevamente más tarde."));
    }

    private static OpenApiResponse Problem(string description, string title, string detail) =>
        new()
        {
            Description = description,
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["application/problem+json"] = new OpenApiMediaType
                {
                    Schema = new OpenApiSchema
                    {
                        Type = "object",
                        Properties = new Dictionary<string, OpenApiSchema>
                        {
                            ["type"] = new() { Type = "string", Example = new OpenApiString("https://tools.ietf.org/html/rfc9110#section-15.5.1") },
                            ["title"] = new() { Type = "string", Example = new OpenApiString(title) },
                            ["status"] = new() { Type = "integer", Format = "int32", Example = new OpenApiInteger(400) },
                            ["detail"] = new() { Type = "string", Example = new OpenApiString(detail) },
                            ["instance"] = new() { Type = "string", Example = new OpenApiString("/api/vehicles") }
                        }
                    }
                }
            }
        };
}

/// <summary>Documenta las cabeceras que añaden los middlewares a cada respuesta.</summary>
internal sealed class ResponseHeadersOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        foreach (var response in operation.Responses.Values)
        {
            response.Headers ??= new Dictionary<string, OpenApiHeader>();
            response.Headers.TryAdd(CorrelationIdMiddleware.HeaderName, new OpenApiHeader
            {
                Description = "Identificador de correlación de la solicitud.",
                Schema = new OpenApiSchema { Type = "string", Example = new OpenApiString("a1b2c3d4e5f6789012345678abcdef01") }
            });
            response.Headers.TryAdd(ResponseTimeMiddleware.HeaderName, new OpenApiHeader
            {
                Description = "Tiempo de procesamiento en milisegundos.",
                Schema = new OpenApiSchema { Type = "integer", Format = "int64", Example = new OpenApiLong(42) }
            });
            response.Headers.TryAdd(ApiVersionHeaderMiddleware.HeaderName, new OpenApiHeader
            {
                Description = "Versión publicada de la API.",
                Schema = new OpenApiSchema { Type = "string", Example = new OpenApiString("1.0") }
            });
        }
    }
}
