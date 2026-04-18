using Application.Layer.Interfaces;
using MediatR;

namespace Application.Layer.DataComponentCRUDs.Commands.UpdateById
{
    public class DataComponentUpdateByIdCommandHandler : IRequestHandler<DataComponentUpdateByIdCommand, Unit>
    {
        private readonly IDataComponentRepository _repository;

        public DataComponentUpdateByIdCommandHandler(IDataComponentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DataComponentUpdateByIdCommand request, CancellationToken cancellationToken)
        {
            var component = await _repository.GetByIdAsync(request.Id);

            if (component == null)
            {
                throw new KeyNotFoundException($"DataComponent with ID {request.Id} not found.");
            }

            component.Name = request.Name;
            component.Description = request.Description;

            await _repository.UpdateAsync(component);
            return Unit.Value;
        }
    }
}
