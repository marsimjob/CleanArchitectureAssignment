using Application.Layer.DTOs;
using Application.Layer.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Layer.DataComponentCRUDs.Query.GetById
{
    public class DataComponentGetByIdQueryHandler : IRequestHandler<DataComponentGetByIdQuery, DataComponentDto>
    {
        private readonly IDataComponentRepository _repository;
        private readonly IMapper _mapper;
        public DataComponentGetByIdQueryHandler(IDataComponentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;   
        }

        public async Task<DataComponentDto> Handle(DataComponentGetByIdQuery request, CancellationToken cancellationToken)
        {
            var component = await _repository.GetByIdAsync(request.Id);

            if (component == null)
            {
                throw new KeyNotFoundException($"DataComponent with ID {request.Id} not found.");
            }

            var dto = _mapper.Map<DataComponentDto>(component);

            return dto;
        }
    }
}
