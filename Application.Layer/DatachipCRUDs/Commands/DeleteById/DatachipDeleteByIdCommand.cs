using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DatachipCRUDs.Commands.DeleteById
{
    public record DatachipDeleteByIdCommand (int id): IRequest<Unit>
    {
    }
}
