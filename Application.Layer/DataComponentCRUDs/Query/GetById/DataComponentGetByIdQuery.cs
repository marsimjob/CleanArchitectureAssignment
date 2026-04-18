using Application.Layer.DTOs;
using MediatR;

namespace Application.Layer.DataComponentCRUDs.Query.GetById
{
    public record DataComponentGetByIdQuery(int Id) : IRequest<DataComponentDto>
    {
    }
}
