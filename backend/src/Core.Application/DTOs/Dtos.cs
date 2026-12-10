using System.Text.Json.Serialization;
using Core.Domain.Enums;

namespace Core.Application.DTOs;

/// <summary>Vista de una unidad vehicular con el nombre de su propietario.</summary>
public record VehicleDto(
    Guid Id,
    string ControlNumber,
    string Plate,
    string Brand,
    string Model,
    int Year,
    string Color,
    OperationalStatus OperationalStatus,
    string? StatusReason,
    DateOnly InsuranceExpiry,
    Guid OwnerId,
    string OwnerName);

/// <summary>Vista de una persona (socio, conductor o ambos) con sus vencimientos documentales.</summary>
public record PersonDto(
    Guid Id,
    string IdNumber,
    string FullName,
    string Phone,
    PersonRole Role,
    string? LicenseNumber,
    DateOnly? LicenseExpiry,
    DateOnly? MedicalCertificateExpiry);

/// <summary>Vista de una cuota con la placa de la unidad y el nombre del responsable.</summary>
public record FeeDto(
    Guid Id,
    Guid VehicleId,
    string Plate,
    string ResponsibleName,
    FeeConcept Concept,
    string? Reason,
    string Period,
    decimal ExpectedAmountUsd,
    DateOnly DueDate,
    FeeStatus Status,
    string? ReceiptNumber);

/// <summary>Página de resultados junto con los datos necesarios para paginar.</summary>
public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount);

/// <summary>Solicitud para cambiar el estado operativo de una unidad.</summary>
/// <param name="Status">
/// Estado destino. Es obligatorio en el JSON: sin <see cref="JsonRequiredAttribute"/>, una propiedad omitida
/// tomaría el valor 0 del enum (Activo) y reactivaría la unidad sin que el cliente lo indique.
/// </param>
/// <param name="Reason">Motivo; obligatorio para Suspendido y Fuera de Servicio.</param>
public record ChangeVehicleStatusRequest([property: JsonRequired] OperationalStatus Status, string? Reason);

/// <summary>Credenciales de acceso al panel administrativo.</summary>
public record LoginRequest(string Email, string Password);

/// <summary>
/// Resultado de autenticación. Los tokens viajan en cookies HttpOnly;
/// el cuerpo solo expone el rol (nunca PasswordHash).
/// </summary>
public record LoginResponse(string Role, DateTime AccessTokenExpiresAtUtc);

/// <summary>Par de tokens emitidos tras login o refresh (solo para fijar cookies).</summary>
public record AuthTokenPair(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    DateTime RefreshTokenExpiresAtUtc,
    string Role);

/// <summary>Resultado de login/refresh listo para que la API fije cookies.</summary>
public record AuthSessionResult(LoginResponse Response, AuthTokenPair Tokens);

/// <summary>Estado de salud de la API y de su conexión con la base de datos.</summary>
/// <param name="Database">Texto en español: "conectada" o "no disponible".</param>
public record HealthStatusDto(
    string Status,
    string Service,
    string Framework,
    string Database,
    DateTime Timestamp);
