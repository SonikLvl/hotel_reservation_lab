using DAL.Data;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HotelContext _context;

        // Приватні поля для зберігання екземплярів репозиторіїв
        private IBookingRepository _bookings;
        private IRoomRepository _rooms;
        private IGuestRepository _guests;
        private ICategoryRepository _categories;

        public UnitOfWork(HotelContext context)
        {
            _context = context;
        }

        // Реалізація патерну Lazy Loading: репозиторій створюється тільки при зверненні
        public IBookingRepository Bookings
        {
            get
            {
                if (_bookings == null)
                    _bookings = new BookingRepository(_context);
                return _bookings;
            }
        }

        public IRoomRepository Rooms
        {
            get
            {
                if (_rooms == null)
                    _rooms = new RoomRepository(_context);
                return _rooms;
            }
        }

        public IGuestRepository Guests
        {
            get
            {
                if (_guests == null)
                    _guests = new GuestRepository(_context);
                return _guests;
            }
        }

        public ICategoryRepository Categories
        {
            get
            {
                if (_categories == null)
                    _categories = new CategoryRepository(_context);
                return _categories;
            }
        }

        // МІСЦЕ ТРАНЗАКЦІЇ
        // Всі Add/Update/Delete, відправляться в БД одним пакетом саме тут.
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
