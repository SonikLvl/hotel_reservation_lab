using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTO;

namespace BLL.Interfaces
{
    public interface IGuestService
    {
        Task<GuestDto> GetGuestByPhoneAsync(string phoneNumber);

        // Отримання історії бронювань
        Task<IEnumerable<BookingHistoryDto>> GetGuestHistoryAsync(int guestId);

        // Повертає ID створеного або оновленого гостя
        Task<int> RegisterOrUpdateGuestAsync(GuestDto guestDto);
    }
}