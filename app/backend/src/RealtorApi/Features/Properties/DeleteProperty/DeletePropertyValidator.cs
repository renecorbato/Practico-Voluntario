using FluentValidation;

namespace RealtorApi.Features.Properties.DeleteProperty;

public sealed class DeletePropertyValidator : AbstractValidator<DeletePropertyQuery>
{
    public DeletePropertyValidator()
    {
        RuleFor(query => query.RawId)
            .NotEmpty()
            .WithMessage("id es obligatorio.");

        RuleFor(query => query.Id)
            .NotNull()
            .WithName("id")
            .WithMessage("id debe ser un UUID canónico.");
    }
}
