using FluentValidation;

namespace Application.Layer.DataComponentCRUDs.Commands.UpdateById
{
    public class DataComponentUpdateByIdCommandValidator : AbstractValidator<DataComponentUpdateByIdCommand>
    {
        public DataComponentUpdateByIdCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.");
        }
    }
}
