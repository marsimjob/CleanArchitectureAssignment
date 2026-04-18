using MediatR;

namespace Application.Layer.DataComponentCRUDs.Commands.DeleteById
{
    public record DataComponentDeleteByIdCommand(int Id) : IRequest<Unit>
    {
    }
}
