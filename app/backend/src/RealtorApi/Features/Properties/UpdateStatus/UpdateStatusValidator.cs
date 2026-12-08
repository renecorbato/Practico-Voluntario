using FluentValidation;

namespace RealtorApi.Features.Properties.UpdateStatus;

public sealed class UpdateStatusValidator : AbstractValidator<UpdateStatusRequest>
{
    public UpdateStatusValidator()
    {
        RuleFor(request => request.Status)
            .NotEmpty()
            .Must(status => status is PropertyStatus.Available
                or PropertyStatus.Rented
                or PropertyStatus.Maintenance)
            .WithMessage("status debe ser uno de los valores permitidos.");
    }
}