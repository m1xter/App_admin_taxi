using Core.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuración común de todas las entidades que heredan de <see cref="BaseEntity"/>:
/// clave primaria, columnas de auditoría y filtro global de borrado lógico.
/// </summary>
public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T>
    where T : BaseEntity
{
    /// <summary>Aplica la configuración base y luego delega en la configuración propia de la entidad.</summary>
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(e => e.Id);

        // El identificador lo genera la aplicación, no la base de datos.
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(e => e.IsDeleted).IsRequired();

        // Filtro global: las consultas excluyen automáticamente los registros dados de baja.
        builder.HasQueryFilter(e => !e.IsDeleted);

        ConfigureEntity(builder);
    }

    /// <summary>Configuración específica de cada entidad.</summary>
    protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);
}
