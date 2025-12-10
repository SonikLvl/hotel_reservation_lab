using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        // Отримати всі бронювання для конкретної кімнати (включаючи майбутні)
        Task<IEnumerable<Booking>> GetByRoomIdAsync(int roomId);

        // Отримати історію бронювань конкретного гостя
        Task<IEnumerable<Booking>> GetByGuestIdAsync(int guestId);

        // Ключовий метод: знайти бронювання, які перетинаються з датами (для перевірки зайнятості)
        Task<IEnumerable<Booking>> GetConflictingBookingsAsync(int roomId, DateTime checkIn, DateTime checkOut);
    }
}
