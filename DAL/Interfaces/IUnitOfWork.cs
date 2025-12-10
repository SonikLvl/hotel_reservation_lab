using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBookingRepository Bookings { get; }
        IRoomRepository Rooms { get; }
        IGuestRepository Guests { get; }
        ICategoryRepository Categories { get; }

        // Зберігає всі зміни в базі даних
        Task<int> SaveChangesAsync();
    }
}
