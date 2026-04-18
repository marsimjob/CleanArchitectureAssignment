using Application.Layer.Interfaces;
using Domain.Layer.Models;
using MediatR;

namespace Application.Layer.DataComponentCRUDs.Commands.Create
{
    public class DataComponentCreateCommandHandler : IRequestHandler<DataComponentCreateCommand, Unit>
    {
        private readonly IDataComponentRepository _repository;

        public DataComponentCreateCommandHandler(IDataComponentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DataComponentCreateCommand request, CancellationToken cancellationToken)
        {
            var component = new DataComponent
            {
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repository.AddAsync(component);
            return Unit.Value;
        }
    }
}
