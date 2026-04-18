using FluentValidation;

namespace Application.Layer.DataComponentCRUDs.Commands.DeleteById
{
    public class DataComponentDeleteByIdCommandValidator : AbstractValidator<DataComponentDeleteByIdCommand>
    {
        public DataComponentDeleteByIdCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
