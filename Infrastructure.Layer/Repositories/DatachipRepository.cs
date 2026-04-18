using Application.Layer.Interfaces;
using Domain.Layer.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Layer.Repositories
{
    public class DatachipRepository : IDatachipRepository
    {
        private readonly AppDbContext _context;

        public DatachipRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Datachip>> GetAllAsync()
        {
            return await _context.Datachips.ToListAsync();
        }

        public async Task<Datachip?> GetByIdAsync(int id)
        {
            return await _context.Datachips.FindAsync(id);
        }

        public async Task AddAsync(Datachip datachip)
        {
            await _context.Datachips.AddAsync(datachip);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Datachip datachip)
        {
            _context.Datachips.Update(datachip);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var datachip = await _context.Datachips.FindAsync(id);
            if (datachip != null)
            {
                _context.Datachips.Remove(datachip);
                await _context.SaveChangesAsync();
            }
        }
    }
}
