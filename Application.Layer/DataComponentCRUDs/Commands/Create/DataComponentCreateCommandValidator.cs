using FluentValidation;

namespace Application.Layer.DataComponentCRUDs.Commands.Create
{
    public class DataComponentCreateCommandValidator : AbstractValidator<DataComponentCreateCommand>
    {
        public DataComponentCreateCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.");
        }
    }
}
