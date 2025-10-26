using AutoMapper;
using Domain.Entities;
using Service.DTOs.City;
using Service.DTOs.Country;

namespace Service.Helpers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<CountryCreateDto,Country>();
            CreateMap<Country, CountryDto>()
                .ForMember(dest => dest.CityName,
                opt => opt.MapFrom(src => src.Cities.Select(c => c.Name).ToList()));
            CreateMap<CountryEditDto, Country>();

            CreateMap<CityCreateDto, City>();
            CreateMap<City, CityDto>()
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country.Name));
            CreateMap<CityEditDto, City>();
        }
    }
}