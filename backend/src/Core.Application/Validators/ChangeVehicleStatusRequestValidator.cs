using Core.Application.DTOs;
using Core.Domain.Enums;
using FluentValidation;

namespace Core.Application.Validators;

/// <summary>Validación de forma del cambio de estado operativo.</summary>
public sealed class ChangeVehicleStatusRequestValidator : AbstractValidator<ChangeVehicleStatusRequest>
{
    public ChangeVehicleStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("El estado operativo no es válido.");

        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("El motivo es obligatorio para Suspendido y Fuera de Servicio.")
            .When(x => x.Status is OperationalStatus.Suspended or OperationalStatus.OutOfService);
    }
}
