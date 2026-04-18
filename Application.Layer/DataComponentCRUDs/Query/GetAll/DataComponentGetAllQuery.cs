using Application.Layer.DTOs;
using MediatR;

namespace Application.Layer.DataComponentCRUDs.Query.GetAll
{
    public record DataComponentGetAllQuery : IRequest<List<DataComponentDto>>
    {
    }
}
