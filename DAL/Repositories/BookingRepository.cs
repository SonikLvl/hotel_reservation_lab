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
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(HotelContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Booking>> GetByGuestIdAsync(int guestId)
        {
            return await _dbSet
                .Where(b => b.GuestId == guestId)
                .Include(b => b.Room) // Підвантажуємо дані про кімнату
                .OrderByDescending(b => b.CheckInDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByRoomIdAsync(int roomId)
        {
            return await _dbSet
                .Where(b => b.RoomId == roomId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetConflictingBookingsAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            // Логіка перетину дат:
            // (StartA <= EndB) and (EndA >= StartB)
            // Також виключаємо скасовані броні
            return await _dbSet
                .Where(b => b.RoomId == roomId &&
                            b.Status != BookingStatus.Cancelled &&
                            b.CheckInDate < checkOut &&
                            b.CheckOutDate > checkIn)
                .ToListAsync();
        }
    }
}
