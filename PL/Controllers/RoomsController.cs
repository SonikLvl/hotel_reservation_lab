using Microsoft.AspNetCore.Mvc;
using BLL.Interfaces;
using BLL.DTO;

namespace MyHotel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        /// <summary>
        /// Отримати список усіх номерів
        /// GET: api/rooms
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            return Ok(rooms);
        }

        /// <summary>
        /// Отримати деталі конкретного номера
        /// GET: api/rooms/5
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var room = await _roomService.GetRoomByIdAsync(id);
                return Ok(room);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Додати нову кімнату
        /// POST: api/rooms
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomDto roomDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _roomService.CreateRoomAsync(roomDto);
                // Повертаємо 201 (Created) або просто 200 OK
                return Ok(new { message = "Номер успішно створено" });
            }
            catch (ArgumentException ex)
            {
                // Наприклад, якщо вказана неіснуюча категорія
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Оновити існуючий номер
        /// PUT: api/rooms/5
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RoomDto roomDto)
        {
            // Перевірка на відповідність ID в URL та в тілі запиту
            if (id != roomDto.Id)
                return BadRequest(new { message = "ID в URL не співпадає з ID в тілі запиту" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _roomService.UpdateRoomAsync(roomDto);
                return Ok(new { message = "Дані номера оновлено" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Змінити статус обслуговування (ремонт)
        /// PATCH: api/rooms/5/maintenance?status=true
        /// </summary>
        [HttpPatch("{id}/maintenance")]
        public async Task<IActionResult> SetMaintenanceStatus(int id, [FromQuery] bool status)
        {
            try
            {
                await _roomService.SetRoomStatusAsync(id, status);
                var statusMessage = status ? "виведено на ремонт" : "повернуто в експлуатацію";
                return Ok(new { message = $"Номер {id} {statusMessage}" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}