using AutoMapper;
using ETL.Domain.Models.DTOs;
using ETL.Domain.Models.Entities;

namespace ETL.Mapping;

public class TripMappingProfile : Profile
{
    public TripMappingProfile()
    {
        CreateMap<CsvRecord, TripEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        CreateMap<Trip, TripEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}