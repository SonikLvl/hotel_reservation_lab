using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRoomRepository : IGenericRepository<Room>
    {
        // Отримати номери певної категорії
        Task<IEnumerable<Room>> GetRoomsByCategoryAsync(int categoryId);

        // Отримати номер разом з категорією (Eager Loading / Include)
        Task<Room> GetRoomWithCategoryAsync(int id);

        // Отримати всі номери з категоріями
        Task<IEnumerable<Room>> GetAllWithCategoriesAsync();
    }
}
