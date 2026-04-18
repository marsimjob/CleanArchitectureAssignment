using Application.Layer.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DatachipCRUDs.Commands.DeleteById
{
    public class DatachipDeleteByIdCommandHandler : IRequestHandler<DatachipDeleteByIdCommand, Unit>
    {
        private readonly IDatachipRepository _datachipRepository;
        public DatachipDeleteByIdCommandHandler(IDatachipRepository datachipRepository)
        {
            _datachipRepository = datachipRepository;
        }
        public async Task<Unit> Handle(DatachipDeleteByIdCommand request, CancellationToken cancellationToken)
        {
           var datachip = await _datachipRepository.GetByIdAsync(request.id);

            if
                (datachip == null)
            {
                throw new KeyNotFoundException($"Datachip with ID {request.id} not found.");
            }

            datachip.IsActive = false; // soft deletion
            await _datachipRepository.UpdateAsync(datachip);

            return Unit.Value;
        }
    }
}
