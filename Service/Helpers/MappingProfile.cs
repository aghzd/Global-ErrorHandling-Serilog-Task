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
            CreateMap<Country, CountryDto>();
            CreateMap<CountryEditDto, Country>();

            CreateMap<CityCreateDto, City>();
            CreateMap<City, CityDto>();
            CreateMap<CityEditDto, City>();
        }
    }
}
