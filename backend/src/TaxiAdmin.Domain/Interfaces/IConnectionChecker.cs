namespace TaxiAdmin.Domain.Interfaces;

public interface IConnectionChecker
{
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);
}
