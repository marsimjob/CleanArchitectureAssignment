using Application.Layer.DTOs;
using Application.Layer.Interfaces;
using AutoMapper;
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
        private readonly IMapper _mapper;

        public DatachipGetByIdQueryHandler(IDatachipRepository datachipRepository, IMapper mapper)
        {
            _datachipRepository = datachipRepository;
                        _mapper = mapper;
        }
        public async Task<DatachipDto> Handle(DatachipGetByIdQuery request, CancellationToken cancellationToken)
        {
            var chip = await _datachipRepository.GetByIdAsync(request.id);

            if(chip == null)
            {
                throw new Exception($"Datachip with ID {request.id} not found.");
            }

            var dto = _mapper.Map<DatachipDto>(chip);

            return dto;
        }
    }
}
