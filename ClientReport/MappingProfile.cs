using AutoMapper;
using ClientReport.Dtos;
using ClientReport.Entities;

namespace ClientReport
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ClientDetails, ClientDetailsDto>();
        }
    }
}
