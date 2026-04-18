using Application.Layer.Interfaces;
using MediatR;

namespace Application.Layer.DataComponentCRUDs.Commands.DeleteById
{
    public class DataComponentDeleteByIdCommandHandler : IRequestHandler<DataComponentDeleteByIdCommand, Unit>
    {
        private readonly IDataComponentRepository _repository;

        public DataComponentDeleteByIdCommandHandler(IDataComponentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DataComponentDeleteByIdCommand request, CancellationToken cancellationToken)
        {
            var component = await _repository.GetByIdAsync(request.Id);

            if (component == null)
            {
                throw new KeyNotFoundException($"DataComponent with ID {request.Id} not found.");
            }

            component.IsActive = false; // soft deletion

            await _repository.UpdateAsync(component);
            return Unit.Value;
        }
    }
}
