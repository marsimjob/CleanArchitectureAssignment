using Application.Layer.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DatachipCRUDs.Query.GetById
{
    public record DatachipGetByIdQuery (int id) : IRequest<DatachipDto> { }
}
