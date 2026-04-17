using MediatR;
using Application.Layer.DTOs;

namespace Application.Layer.DatachipCRUDs.Query.GetAll
{
    public record DatachipGetAllQuery : IRequest<List<DatachipDto>>
    {
    }
}
