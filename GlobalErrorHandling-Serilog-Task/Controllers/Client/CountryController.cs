using Microsoft.AspNetCore.Mvc;
using Service.Services.Interfaces;

namespace GlobalErrorHandling_Serilog_Task.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }
        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id)
        {
            try
            {
                var country = await _countryService.GetByIdAsync(id);
                return Ok(country);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string search)
        {
           
            try
            {
                var countries = await _countryService.SearchAsync(search);
                return Ok(countries);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
