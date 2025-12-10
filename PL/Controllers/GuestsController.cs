using Microsoft.AspNetCore.Mvc;
using BLL.Interfaces;
using BLL.DTO;

namespace MyHotel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestService _guestService;

        public GuestsController(IGuestService guestService)
        {
            _guestService = guestService;
        }

        /// <summary>
        /// Знайти клієнта за номером телефону
        /// GET: api/guests/search?phone=0991234567
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> GetByPhone([FromQuery] string phone)
        {
            var guest = await _guestService.GetGuestByPhoneAsync(phone);

            if (guest == null)
                return NotFound(new { message = "Клієнта з таким номером не знайдено" });

            return Ok(guest);
        }

        /// <summary>
        /// Реєстрація нового або оновлення існуючого клієнта
        /// POST: api/guests
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RegisterOrUpdate([FromBody] GuestDto guestDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var guestId = await _guestService.RegisterOrUpdateGuestAsync(guestDto);

            return Ok(new { message = "Дані клієнта збережено", guestId = guestId });
        }

        /// <summary>
        /// Отримати історію бронювань клієнта
        /// GET: api/guests/5/history
        /// </summary>
        [HttpGet("{id}/history")]
        public async Task<IActionResult> GetHistory(int id)
        {
            try
            {
                var history = await _guestService.GetGuestHistoryAsync(id);
                return Ok(history);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}