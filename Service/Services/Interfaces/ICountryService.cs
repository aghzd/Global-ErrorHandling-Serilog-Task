using Service.DTOs.City;
using Service.DTOs.Country;

namespace Service.Services.Interfaces
{
    public interface ICountryService
    {
        Task CreateAsync(CountryCreateDto model);
        Task<IEnumerable<CountryDto>> GetAllAsync();
        Task<CountryDto> GetByIdAsync(int id);
        Task EditAsync(int id, CountryEditDto model);
        Task DeleteAsync(int id);
        Task<IEnumerable<CountryDto>> SearchAsync(string search);
    }
}
