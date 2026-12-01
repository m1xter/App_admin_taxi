namespace Core.Domain.Common;

/// <summary>
/// Entidad base de todo el dominio. Aporta identificador, auditoría en UTC y borrado lógico.
/// </summary>
public abstract class BaseEntity
{
    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    /// <summary>Identificador único (UUID) generado por la aplicación.</summary>
    public Guid Id { get; protected set; }

    /// <summary>Fecha y hora de creación en UTC.</summary>
    public DateTime CreatedAt { get; protected set; }

    /// <summary>Fecha y hora de la última modificación en UTC. La actualiza el DbContext al guardar.</summary>
    public DateTime UpdatedAt { get; protected set; }

    /// <summary>Indica baja lógica. Los registros nunca se eliminan físicamente.</summary>
    public bool IsDeleted { get; protected set; }

    /// <summary>Marca el registro como dado de baja (borrado lógico).</summary>
    public void MarkAsDeleted()
    {
        IsDeleted = true;
    }
}
