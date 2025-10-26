using AutoMapper;
using Domain.Entities;
using Repository.Repositories.Interfaces;
using Service.DTOs.City;
using Service.Helpers.Exceptions;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;
        public CityService(ICityRepository cityRepository,
                           IMapper mapper,
                           ICountryRepository countryRepository)
        {
            _cityRepository = cityRepository;
            _mapper = mapper;
            _countryRepository = countryRepository;
        }
        public async Task CreateAsync(CityCreateDto model)
        {
            if (!await _countryRepository.IsTrueCountryAsync(model.CountryId))
                throw new NotFoundException("Country not found");
            await _cityRepository.CreateAsync(_mapper.Map<City>(model));
        }

        public async Task DeleteAsync(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null) throw new NotFoundException("City not found");
            await _cityRepository.DeleteAsync(city);
        }

        public async Task EditAsync(int id, CityEditDto model)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null) throw new NotFoundException("City not found");
            if (!await _countryRepository.IsTrueCountryAsync(model.CountryId))
                throw new NotFoundException("Country not found");
            await _cityRepository.EditAsync(_mapper.Map(model,city));
        }

        public async Task<IEnumerable<CityDto>> GetAllAsync()
        {
            var cities = await _cityRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CityDto>>(cities);
        }

        public async Task<CityDto> GetByIdAsync(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null) throw new NotFoundException("City not found");
            return _mapper.Map<CityDto>(city);
        }

        public async Task<IEnumerable<CityDto>> SearchAsync(string search)
        {
            var cities = _cityRepository.SearchAsync(search);
            return await _mapper.Map<Task<IEnumerable<CityDto>>>(cities);
        }
    }
}