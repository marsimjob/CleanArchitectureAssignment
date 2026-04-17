using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DatachipCRUDs.Commands.DeleteById
{
    public class DatachipDeleteByIdCommandValidator : AbstractValidator<DatachipDeleteByIdCommand>
    {
        public DatachipDeleteByIdCommandValidator()
        {
            RuleFor(x => x.id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
