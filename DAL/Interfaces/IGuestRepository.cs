using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IGuestRepository : IGenericRepository<Guest>
    {
        // Знайти гостя за номером телефону (для швидкого бронювання)
        Task<Guest> GetByPhoneAsync(string phoneNumber);

        // Знайти за email
        Task<Guest> GetByEmailAsync(string email);

        // Перевірити, чи існує гість з таким телефоном
        Task<bool> ExistsAsync(string phoneNumber);
    }
}
