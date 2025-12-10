using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTO;

namespace BLL.Interfaces
{
    public interface IBookingService
    {
        // Пошук вільних номерів
        Task<IEnumerable<RoomDto>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, int? categoryId = null);

        // Створення броні (статус Reserved)
        Task<BookingResultDto> CreateReservationAsync(CreateBookingDto bookingData);

        // Заселення (статус CheckedIn)
        Task<BookingResultDto> CheckInGuestAsync(CreateBookingDto checkInData);

        // Підтвердження заїзду по існуючій броні
        Task ConfirmCheckInAsync(int bookingId);

        // Виселення та формування рахунку
        Task<InvoiceDto> CheckOutGuestAsync(int bookingId);

        // Скасування
        Task CancelBookingAsync(int bookingId);
    }
}