using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
    public class CountryRepository : BaseRepository<Country>,ICountryRepository
    {
        private readonly AppDbContext _context;

        public CountryRepository(AppDbContext context):base(context) 
        {
            _context = context;
        }

        public async Task<bool> IsTrueCountryAsync(int id)
        {
            return await _context.Countries.AnyAsync(c => c.Id == id);
        }

        public  async Task<IEnumerable<Country>> SearchAsync(string search)
        {
            return await _context.Countries
                .Where(c => c.Name.Contains(search))
                .ToListAsync();
        }
    }
}
