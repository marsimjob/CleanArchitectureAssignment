using Application.Layer.Interfaces;
using Domain.Layer.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Layer.Repositories
{
    public class DataComponentRepository : IDataComponentRepository
    {
        private readonly AppDbContext _context;

        public DataComponentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DataComponent>> GetAllAsync()
        {
            return await _context.DataComponents
                .Include(dc => dc.Datachips)
                .ToListAsync();
        }

        public async Task<DataComponent?> GetByIdAsync(int id)
        {
            return await _context.DataComponents
                .Include(dc => dc.Datachips)
                .FirstOrDefaultAsync(dc => dc.Id == id);
        }

        public async Task AddAsync(DataComponent entity)
        {
            await _context.DataComponents.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DataComponent entity)
        {
            _context.DataComponents.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var component = await _context.DataComponents.FindAsync(id);
            if (component != null)
            {
                _context.DataComponents.Remove(component);
                await _context.SaveChangesAsync();
            }
        }
    }
}
