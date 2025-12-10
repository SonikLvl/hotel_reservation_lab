using Microsoft.AspNetCore.Mvc;
using BLL.Interfaces;
using BLL.DTO;

namespace MyHotel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        /// <summary>
        /// Пошук вільних номерів на вказаний період
        /// GET: api/bookings/available?checkIn=2023-11-01&checkOut=2023-11-05&categoryId=1
        /// </summary>
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableRooms(
            [FromQuery] DateTime checkIn,
            [FromQuery] DateTime checkOut,
            [FromQuery] int? categoryId)
        {
            try
            {
                var rooms = await _bookingService.GetAvailableRoomsAsync(checkIn, checkOut, categoryId);
                return Ok(rooms);
            }
            catch (ArgumentException ex)
            {
                // Помилка в датах (наприклад, дата виїзду раніше заїзду)
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Створення нового бронювання (Статус: Reserved)
        /// POST: api/bookings/reserve
        /// </summary>
        [HttpPost("reserve")]
        public async Task<IActionResult> CreateReservation([FromBody] CreateBookingDto bookingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _bookingService.CreateReservationAsync(bookingDto);

            if (!result.IsSuccess)
            {
                // Якщо номер зайнятий або інша бізнес-помилка
                return BadRequest(new { message = result.Message });
            }

            // 200 OK з деталями створеної броні
            return Ok(result);
        }

        /// <summary>
        /// Миттєве заселення "з вулиці" без попередньої броні (Статус: CheckedIn)
        /// POST: api/bookings/check-in
        /// </summary>
        [HttpPost("check-in")]
        public async Task<IActionResult> CheckInNewGuest([FromBody] CreateBookingDto bookingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _bookingService.CheckInGuestAsync(bookingDto);

            if (!result.IsSuccess)
            {
                return BadRequest(new { message = result.Message });
            }

            return Ok(result);
        }

        /// <summary>
        /// Підтвердження заїзду клієнта по існуючій броні
        /// POST: api/bookings/{id}/confirm
        /// </summary>
        [HttpPost("{id}/confirm")]
        public async Task<IActionResult> ConfirmCheckIn(int id)
        {
            try
            {
                await _bookingService.ConfirmCheckInAsync(id);
                return Ok(new { message = "Заселення підтверджено успішно." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                // Наприклад, якщо бронь вже скасована або клієнт вже заселений
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Виселення клієнта та отримання рахунку
        /// POST: api/bookings/{id}/checkout
        /// </summary>
        [HttpPost("{id}/checkout")]
        public async Task<IActionResult> CheckOut(int id)
        {
            try
            {
                var invoice = await _bookingService.CheckOutGuestAsync(id);
                return Ok(invoice);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                // Спроба виселити того, хто ще не заселився
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Скасування бронювання
        /// POST: api/bookings/{id}/cancel
        /// </summary>
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            try
            {
                await _bookingService.CancelBookingAsync(id);
                return Ok(new { message = "Бронювання скасовано." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                // Не можна скасувати завершене проживання
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}