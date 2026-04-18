using Application.Layer.DTOs;
using Domain.Layer.Models;
using AutoMapper;

namespace Application.Layer.Mappings
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<Datachip, DatachipDto>()
                .ForMember(dest => dest.StorageAmount, opt => opt.MapFrom(src => src.StorageCapacity.Amount)) // Maps the Amount property of StorageCapacity to StorageAmount in DatachipDto
                .ForMember(dest => dest.StorageUnit, opt => opt.MapFrom(src => src.StorageCapacity.Unit)); // Maps the Unit property of StorageCapacity to StorageUnit in DatachipDto

            CreateMap<DataComponent, DataComponentDto>();

        }
    }
}