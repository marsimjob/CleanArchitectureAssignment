using MediatR;
using Domain.Layer.Models;
using System.Collections.Generic;

namespace Application.Layer.Query.Datachip.GetAll
{
    public record DatachipGetAllQuery : IRequest<List<Datachip>>
    {
    }
}
