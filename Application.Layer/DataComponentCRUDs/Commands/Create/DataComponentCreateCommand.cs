using MediatR;

namespace Application.Layer.DataComponentCRUDs.Commands.Create
{
    public class DataComponentCreateCommand : IRequest<Unit>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
