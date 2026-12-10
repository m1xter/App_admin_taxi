using Core.Application.DTOs;
using Core.Application.Interfaces;
using Core.Application.Interfaces.Repositories;
using Core.Application.Options;
using Core.Domain.Common;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.Extensions.Options;

namespace Core.Application.Services;

/// <summary>
/// Orquesta los casos de uso de las unidades. Consulta los datos de otros registros que las reglas
/// necesitan y delega la validación de la transición en la entidad.
/// </summary>
public class VehicleService(
    IVehicleRepository vehicleRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider) : IVehicleService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<VehicleDto>> GetAllAsync(OperationalStatus? status, CancellationToken cancellationToken = default) =>
        vehicleRepository.GetAllAsync(status, cancellationToken);

    /// <inheritdoc />
    public async Task<VehicleDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await vehicleRepository.GetDtoByIdAsync(id, cancellationToken)
        ?? throw new KeyNotFoundException($"No existe el vehículo con id {id}.");

    /// <inheritdoc />
    public async Task ChangeStatusAsync(
        Guid id,
        OperationalStatus status,
        string? reason,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await vehicleRepository.GetForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe el vehículo con id {id}.");

        // Solo se consultan los datos externos que la transición solicitada realmente necesita.
        var hasOpenAssignment = status == OperationalStatus.OutOfService
            && await vehicleRepository.HasOpenAssignmentAsync(id, cancellationToken);

        var overdueFees = vehicle.OperationalStatus == OperationalStatus.Suspended && status == OperationalStatus.Active
            ? await vehicleRepository.CountOverdueFeesAsync(
                id, VenezuelaDate.Today(dateTimeProvider.UtcNow), cancellationToken)
            : 0;

        vehicle.ChangeStatus(status, reason, dateTimeProvider.UtcNow, hasOpenAssignment, overdueFees);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>Casos de uso de las personas.</summary>
public class PersonService(IPersonRepository personRepository) : IPersonService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<PersonDto>> GetAllAsync(PersonRole? role, CancellationToken cancellationToken = default) =>
        personRepository.GetAllAsync(role, cancellationToken);
}

/// <summary>Casos de uso de las cuotas.</summary>
public class FeeService(IFeeRepository feeRepository, IDateTimeProvider dateTimeProvider) : IFeeService
{
    // Tope de registros por página para evitar consultas excesivamente grandes.
    private const int MaxPageSize = 50;

    /// <inheritdoc />
    public Task<PagedResult<FeeDto>> GetPagedAsync(
        FeeStatus? status,
        Guid? vehicleId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default) =>
        feeRepository.GetPagedAsync(
            status,
            vehicleId,
            Math.Max(page, 1),
            Math.Clamp(pageSize, 1, MaxPageSize),
            VenezuelaDate.Today(dateTimeProvider.UtcNow),
            cancellationToken);
}

/// <summary>Reporta el estado de la API y de la conexión con la base de datos.</summary>
public class HealthService(IConnectionChecker connectionChecker, IDateTimeProvider dateTimeProvider) : IHealthService
{
    /// <inheritdoc />
    public async Task<HealthStatusDto> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var isConnected = await connectionChecker.IsAvailableAsync(cancellationToken);

        return new HealthStatusDto(
            Status: "ok",
            Service: "Presentation.API",
            Framework: ".NET 10",
            Database: isConnected ? "conectada" : "no disponible",
            Timestamp: dateTimeProvider.UtcNow);
    }
}

/// <summary>Valida credenciales, lockout y emite access/refresh. No expone PasswordHash.</summary>
public class AuthService(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IRefreshTokenGenerator refreshTokenGenerator,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IOptions<JwtSettings> jwtOptions,
    IOptions<AuthLockoutSettings> lockoutOptions) : IAuthService
{
    /// <inheritdoc />
    public async Task<AuthSessionResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var lockout = lockoutOptions.Value;
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        var now = clock.UtcNow;

        if (user is null)
        {
            throw new UnauthorizedAccessException("Correo o contraseña incorrectos.");
        }

        if (user.IsLockedOut(now))
        {
            throw new UnauthorizedAccessException(
                "La cuenta está temporalmente bloqueada por intentos fallidos. Intente más tarde.");
        }

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.RegisterFailedLogin(
                Math.Max(1, lockout.MaxFailedAttempts),
                TimeSpan.FromMinutes(Math.Max(1, lockout.LockoutMinutes)),
                now);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessException("Correo o contraseña incorrectos.");
        }

        user.RegisterSuccessfulLogin();
        var session = await IssueSessionAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return session;
    }

    /// <inheritdoc />
    public async Task<AuthSessionResult> RefreshAsync(
        string refreshTokenPlain,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshTokenPlain))
        {
            throw new UnauthorizedAccessException("Refresh token ausente o inválido.");
        }

        var now = clock.UtcNow;
        var hash = refreshTokenGenerator.Hash(refreshTokenPlain);
        var existing = await refreshTokenRepository.GetByHashAsync(hash, cancellationToken);
        if (existing is null || !existing.IsActive(now))
        {
            throw new UnauthorizedAccessException("Refresh token ausente o inválido.");
        }

        var user = await userRepository.GetByIdAsync(existing.UserId, cancellationToken)
            ?? throw new UnauthorizedAccessException("Refresh token ausente o inválido.");

        var (plain, newHash) = refreshTokenGenerator.Create();
        existing.Revoke(now, newHash);

        var jwt = jwtOptions.Value;
        var refreshDays = jwt.RefreshExpirationDays <= 0 ? 7 : jwt.RefreshExpirationDays;
        var refreshExpires = now.AddDays(refreshDays);
        await refreshTokenRepository.AddAsync(
            RefreshToken.Create(user.Id, newHash, refreshExpires),
            cancellationToken);

        var accessToken = jwtTokenService.CreateAccessToken(user);
        var accessExpires = now.AddMinutes(jwt.ExpirationMinutes <= 0 ? 15 : jwt.ExpirationMinutes);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthSessionResult(
            new LoginResponse(user.Role.ToString(), accessExpires),
            new AuthTokenPair(accessToken, plain, accessExpires, refreshExpires, user.Role.ToString()));
    }

    /// <inheritdoc />
    public async Task LogoutAsync(string? refreshTokenPlain, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshTokenPlain))
        {
            return;
        }

        var hash = refreshTokenGenerator.Hash(refreshTokenPlain);
        var existing = await refreshTokenRepository.GetByHashAsync(hash, cancellationToken);
        if (existing is null || existing.RevokedAtUtc is not null)
        {
            return;
        }

        existing.Revoke(clock.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<AuthSessionResult> IssueSessionAsync(User user, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var jwt = jwtOptions.Value;
        var (plain, hash) = refreshTokenGenerator.Create();
        var refreshDays = jwt.RefreshExpirationDays <= 0 ? 7 : jwt.RefreshExpirationDays;
        var refreshExpires = now.AddDays(refreshDays);

        await refreshTokenRepository.AddAsync(
            RefreshToken.Create(user.Id, hash, refreshExpires),
            cancellationToken);

        var accessToken = jwtTokenService.CreateAccessToken(user);
        var accessExpires = now.AddMinutes(jwt.ExpirationMinutes <= 0 ? 15 : jwt.ExpirationMinutes);

        return new AuthSessionResult(
            new LoginResponse(user.Role.ToString(), accessExpires),
            new AuthTokenPair(accessToken, plain, accessExpires, refreshExpires, user.Role.ToString()));
    }
}
