using AutoMapper;
using Domain.Entities;
using Repository.Repositories.Interfaces;
using Service.DTOs.Country;
using Service.Helpers.Exceptions;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;
        public CountryService(ICountryRepository countryRepository, IMapper mapper)
        {
            _countryRepository = countryRepository;
            _mapper = mapper;
        }
        public async Task CreateAsync(CountryCreateDto model)
        {
            await _countryRepository.CreateAsync(_mapper.Map<Country>(model));
        }

        public async Task DeleteAsync(int id)
        {
            var countries = await _countryRepository.GetByIdAsync(id);
            if (countries == null) throw new NotFoundException("Country not found");
            await _countryRepository.DeleteAsync(_mapper.Map<Country>(countries));
        }

        public async Task EditAsync(int id, CountryEditDto model)
        {
            var country = await _countryRepository.GetByIdAsync(id);
            if (country == null) throw new NotFoundException("Country not found");
            await _countryRepository.EditAsync(_mapper.Map(model, country));
        }

        public async Task<IEnumerable<CountryDto>> GetAllAsync()
        {
            var countries = await _countryRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CountryDto>>(countries);
        }

        public async Task<CountryDto> GetByIdAsync(int id)
        {
            var country = await _countryRepository.GetByIdAsync(id);
            return await _mapper.Map<Task<CountryDto>>(country);
        }

        public async Task<IEnumerable<CountryDto>> SearchAsync(string search)
        {
            var countries = await _countryRepository.SearchAsync(search);
            return _mapper.Map<IEnumerable<CountryDto>>(countries);
        }
    }
}
