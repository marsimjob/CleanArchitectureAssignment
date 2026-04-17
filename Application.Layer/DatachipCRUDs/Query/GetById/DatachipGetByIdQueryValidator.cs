using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DatachipCRUDs.Query.GetById
{
    public class DatachipGetByIdQueryValidator : AbstractValidator<DatachipGetByIdQuery>
    {
        public DatachipGetByIdQueryValidator()
        {
            RuleFor(x => x.id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
