using Application.Layer.DTOs;
using Application.Layer.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DatachipCRUDs.Query.GetById
{
    public class DatachipGetByIdQueryHandler : IRequestHandler<DatachipGetByIdQuery, DatachipDto>
    {
        private readonly IDatachipRepository _datachipRepository;

        public DatachipGetByIdQueryHandler(IDatachipRepository datachipRepository)
        {
            _datachipRepository = datachipRepository;
        }
        public async Task<DatachipDto> Handle(DatachipGetByIdQuery request, CancellationToken cancellationToken)
        {
            var chip = await _datachipRepository.GetByIdAsync(request.id);

            if(chip == null)
            {
                throw new Exception($"Datachip with ID {request.id} not found.");
            }

            var dto = new DatachipDto
            {
                Name = chip.Name,
                Description = chip.Description,
                StorageAmount = chip.StorageCapacity.Amount,
                StorageUnit = chip.StorageCapacity.Unit,
                CreatedAt = chip.CreatedAt
            };

            return dto;
        }
    }
}
