using Microsoft.AspNetCore.Mvc;
using Service.DTOs.Country;
using Service.Services.Interfaces;

namespace GlobalErrorHandling_Serilog_Task.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CountryCreateDto request)
        {
            await _countryService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Created Succesfully");
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var countries = await _countryService.GetAllAsync();
            return Ok(countries);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromQuery] int id)
        {
            try
            {
                await _countryService.DeleteAsync(id);
                return NoContent();
            }
            catch(Exception ex)
            {
                return NotFound(ex.Message); 
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromQuery] int id, [FromBody] CountryEditDto request)
        {
            try
            {
                await _countryService.EditAsync(id, request);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}