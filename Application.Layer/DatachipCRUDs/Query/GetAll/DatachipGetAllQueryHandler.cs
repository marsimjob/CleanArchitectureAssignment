using MediatR;
using Application.Layer.DTOs;
using Application.Layer.Interfaces;

namespace Application.Layer.DatachipCRUDs.Query.GetAll
{
    public class DatachipGetAllQueryHandler : IRequestHandler<DatachipGetAllQuery, List<DatachipDto>>
    {
        private readonly IDatachipRepository _datachipRepository;

        public DatachipGetAllQueryHandler(IDatachipRepository datachipRepository)
        {
            _datachipRepository = datachipRepository;
        }
        public async Task<List<DatachipDto>> Handle(DatachipGetAllQuery request, CancellationToken cancellationToken)
        {
                var datachips = await _datachipRepository.GetAllAsync();
            
            if(datachips == null || !datachips.Any())
            {
                throw new Exception("No datachips found.");
            }

            // Map the Datachip entities to DatachipDto, only including the necessary properties for the list view
            var datachipDtos =
                  datachips.Select(dc => 
                  new DatachipDto
                  {
                      Name = dc.Name,
                      Description = dc.Description,
                      StorageAmount = dc.StorageCapacity.Amount,
                      StorageUnit = dc.StorageCapacity.Unit,
                      CreatedAt = dc.CreatedAt
                  }).ToList();

            return datachipDtos;
        }
    }
}
