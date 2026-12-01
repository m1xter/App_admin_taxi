using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Application.Interfaces.Repositories;

namespace TaxiAdmin.Application.Services;

public class DriverService : IDriverService
{
    private readonly IDriverRepository _driverRepository;

    public DriverService(IDriverRepository driverRepository)
    {
        _driverRepository = driverRepository;
    }

    public Task<IReadOnlyList<DriverDto>> GetAllAsync(bool onlyActive, CancellationToken cancellationToken = default) =>
        _driverRepository.GetAllAsync(onlyActive, cancellationToken);

    public async Task<DriverDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var driver = await _driverRepository.GetWithTaxisAsync(id, cancellationToken);
        if (driver is null)
        {
            return null;
        }

        return new DriverDetailDto(
            driver.Id,
            driver.FullName,
            driver.LicenseNumber,
            driver.PhoneNumber,
            driver.IsActive,
            driver.CreatedAt,
            driver.Taxis
                .Select(taxi => new DriverTaxiDto(taxi.Id, taxi.Plate, taxi.Brand, taxi.Model, taxi.Status))
                .ToList());
    }
}
