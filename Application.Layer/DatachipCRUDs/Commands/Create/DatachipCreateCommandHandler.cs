using Application.Layer.Interfaces;
using Domain.Layer.Models;
using Domain.Layer.ValueObjects;
using MediatR;

namespace Application.Layer.DatachipCRUDs.Commands.Create
{
    public class DatachipCreateCommandHandler : IRequestHandler<DatachipCreateCommand, Unit>
    {
        private readonly IDatachipRepository _datachipRepository;
        public DatachipCreateCommandHandler(IDatachipRepository datachipRepository)
        {
            _datachipRepository = datachipRepository;
        }

        public async Task<Unit> Handle(DatachipCreateCommand request, CancellationToken cancellationToken)
        {
            var datachip = new Datachip
            {
                Name = request.Name,
                Description = request.Description,
                StorageCapacity = new StorageCapacity(request.StorageAmount, request.StorageUnit),
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                DataComponentId = request.DataComponentId
            };

            await _datachipRepository.AddAsync(datachip);
            return Unit.Value;
        }
    }
}
