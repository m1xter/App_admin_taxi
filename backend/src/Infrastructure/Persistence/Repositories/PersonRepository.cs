using Core.Application.DTOs;
using Core.Application.Interfaces.Repositories;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

/// <summary>Repositorio de personas con consultas optimizadas de EF Core.</summary>
public class PersonRepository(ApplicationDbContext context) : IPersonRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<PersonDto>> GetAllAsync(
        PersonRole? role,
        CancellationToken cancellationToken = default)
    {
        var query = context.People.AsNoTracking();

        // Quien tiene rol Ambos cumple tanto el rol de socio como el de conductor.
        if (role.HasValue)
        {
            query = query.Where(p => p.Role == role.Value || p.Role == PersonRole.Both);
        }

        return await query
            .OrderBy(p => p.FullName)
            .Select(p => new PersonDto(
                p.Id,
                p.IdNumber,
                p.FullName,
                p.Phone,
                p.Role,
                p.LicenseNumber,
                p.LicenseExpiry,
                p.MedicalCertificateExpiry))
            .ToListAsync(cancellationToken);
    }
}
