using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DatachipCRUDs.Commands.Create
{
    public class DatachipCreateCommandValidator : AbstractValidator<DatachipCreateCommand>
    {
                public DatachipCreateCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.");
            RuleFor(x => x.StorageAmount).GreaterThan(0).WithMessage("Storage amount must be greater than 0.");
            RuleFor(x => x.StorageUnit).NotEmpty().WithMessage("Storage unit is required (e.g. GB, MB, TB).");
            RuleFor(x => x.DataComponentId).GreaterThan(0).WithMessage("DataComponentId is required.");
        }
    }
}
