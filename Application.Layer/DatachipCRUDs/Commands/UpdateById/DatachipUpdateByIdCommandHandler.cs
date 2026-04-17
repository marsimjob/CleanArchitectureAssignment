using Application.Layer.Interfaces;
using Domain.Layer.ValueObjects;
using MediatR;

namespace Application.Layer.DatachipCRUDs.Commands.UpdateById
{
    public class DatachipUpdateByIdCommandHandler : IRequestHandler<DatachipUpdateByIdCommand, Unit>
    {
        private readonly IDatachipRepository _datachipRepository;

        public DatachipUpdateByIdCommandHandler(IDatachipRepository datachipRepository)
        {
            _datachipRepository = datachipRepository;
        }

        public async Task<Unit> Handle(DatachipUpdateByIdCommand request, CancellationToken cancellationToken)
        {
            var datachip = await _datachipRepository.GetByIdAsync(request.Id);

            if (datachip == null)
            {
                throw new KeyNotFoundException($"Datachip with ID {request.Id} not found.");
            }

            datachip.Name = request.Name;
            datachip.Description = request.Description;
            datachip.StorageCapacity = new StorageCapacity(request.StorageAmount, request.StorageUnit);

            await _datachipRepository.UpdateAsync(datachip);

            return Unit.Value;
        }
    }
}
