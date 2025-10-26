using Service.DTOs.City;

namespace Service.Services.Interfaces
{
    public interface ICityService
    {
        Task CreateAsync(CityCreateDto model);
        Task<IEnumerable<CityDto>> GetAllAsync();
        Task<CityDto> GetByIdAsync(int id);
        Task EditAsync(int id, CityEditDto model);
        Task DeleteAsync(int id);
        Task<IEnumerable<CityDto>> SearchAsync(string search);
    }
}