using Core.Application.Exceptions;
using Core.Application.Interfaces;
using Core.Domain.Common;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core de la aplicación. También actúa como unidad de trabajo (<see cref="IUnitOfWork"/>).
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IUnitOfWork
{
    /// <summary>Personas (socios y conductores).</summary>
    public DbSet<Person> People => Set<Person>();

    /// <summary>Usuarios de acceso al sistema (Admin / Employee).</summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>Refresh tokens (solo hashes) para rotación y revocación.</summary>
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    /// <summary>Unidades vehiculares.</summary>
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    /// <summary>Tasas de cambio diarias.</summary>
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();

    /// <summary>Historial de asignaciones de conductores a unidades.</summary>
    public DbSet<VehicleAssignment> VehicleAssignments => Set<VehicleAssignment>();

    /// <summary>Cuotas y cobros.</summary>
    public DbSet<Fee> Fees => Set<Fee>();

    /// <summary>Gastos operativos.</summary>
    public DbSet<OperatingExpense> OperatingExpenses => Set<OperatingExpense>();

    /// <summary>Carga automáticamente todas las clases IEntityTypeConfiguration del ensamblado.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    /// <summary>
    /// Guarda los cambios sellando la fecha de modificación y bloqueando el borrado físico:
    /// las bajas deben hacerse de forma lógica con <c>IsDeleted</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si se intenta eliminar físicamente una entidad.</exception>
    /// <exception cref="ConcurrencyConflictException">Si otra operación modificó el registro después de leerlo.</exception>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var nowUtc = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Deleted:
                    throw new InvalidOperationException(
                        "Las entidades no se eliminan físicamente; utilice la baja lógica (IsDeleted).");

                case EntityState.Modified:
                    entry.Property(e => e.UpdatedAt).CurrentValue = nowUtc;
                    break;
            }
        }

        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            // Se traduce a una excepción propia para que la capa de aplicación no dependa de EF Core.
            throw new ConcurrencyConflictException(exception);
        }
    }
}
