using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Application.Interfaces.Repositories;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Application.Services;

public class TaxiService : ITaxiService
{
    private const int RecentTripsCount = 5;

    private readonly ITaxiRepository _taxiRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TaxiService(ITaxiRepository taxiRepository, IUnitOfWork unitOfWork)
    {
        _taxiRepository = taxiRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<IReadOnlyList<TaxiDto>> GetAllAsync(TaxiStatus? status, CancellationToken cancellationToken = default) =>
        _taxiRepository.GetAllAsync(status, cancellationToken);

    public Task<TaxiDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _taxiRepository.GetDetailAsync(id, RecentTripsCount, cancellationToken);

    public async Task<bool> UpdateStatusAsync(Guid id, TaxiStatus status, CancellationToken cancellationToken = default)
    {
        var taxi = await _taxiRepository.GetForUpdateAsync(id, cancellationToken);
        if (taxi is null)
        {
            return false;
        }

        if (status == TaxiStatus.Offline)
        {
            await _taxiRepository.LoadActiveTripsAsync(taxi, cancellationToken);

            foreach (var trip in taxi.Trips)
            {
                trip.Status = TripStatus.Cancelled;
            }
        }

        taxi.Status = status;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
