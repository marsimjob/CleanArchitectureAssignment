using MediatR;

namespace Application.Layer.DataComponentCRUDs.Commands.UpdateById
{
    public class DataComponentUpdateByIdCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
