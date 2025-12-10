using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class RoomRepository : GenericRepository<Room>, IRoomRepository
    {
        public RoomRepository(HotelContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Room>> GetAllWithCategoriesAsync()
        {
            return await _dbSet
                .Include(r => r.Category) // Eager Loading
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetRoomsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Where(r => r.CategoryId == categoryId)
                .Include(r => r.Category)
                .ToListAsync();
        }

        public async Task<Room> GetRoomWithCategoryAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Category)
                .FirstOrDefaultAsync(r => r.RoomId == id);
        }
    }
}
