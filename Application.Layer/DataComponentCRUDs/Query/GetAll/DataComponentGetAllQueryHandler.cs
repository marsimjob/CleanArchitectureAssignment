using Application.Layer.DTOs;
using Application.Layer.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Layer.DataComponentCRUDs.Query.GetAll
{
    public class DataComponentGetAllQueryHandler : IRequestHandler<DataComponentGetAllQuery, List<DataComponentDto>>
    {
        private readonly IDataComponentRepository _repository;
        private readonly IMapper _mapper;

        public DataComponentGetAllQueryHandler(IDataComponentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<DataComponentDto>> Handle(DataComponentGetAllQuery request, CancellationToken cancellationToken)
        {
            var components = await _repository.GetAllAsync();

            if (components == null || !components.Any())
            {
                throw new Exception("No data components found.");
            }

            var dtos = _mapper.Map<List<DataComponentDto>>(components);

            return dtos;
        }
    }
}
