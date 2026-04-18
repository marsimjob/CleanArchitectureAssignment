using MediatR;
using Application.Layer.DTOs;
using Application.Layer.Interfaces;
using AutoMapper;

namespace Application.Layer.DatachipCRUDs.Query.GetAll
{
    public class DatachipGetAllQueryHandler : IRequestHandler<DatachipGetAllQuery, List<DatachipDto>>
    {
        private readonly IDatachipRepository _datachipRepository;
        private  readonly IMapper _mapper;
        public DatachipGetAllQueryHandler(IDatachipRepository datachipRepository, IMapper mapper)
        {
            _datachipRepository = datachipRepository;
            _mapper = mapper;
        }
        public async Task<List<DatachipDto>> Handle(DatachipGetAllQuery request, CancellationToken cancellationToken)
        {
                var datachips = await _datachipRepository.GetAllAsync();
            
            if(datachips == null || !datachips.Any())
            {
                throw new Exception("No datachips found.");
            }

            // Map the Datachip entities to DatachipDto, only including the necessary properties for the list view
            var datachipDtos = _mapper.Map<List<DatachipDto>>(datachips);

            return datachipDtos;
        }
    }
}
