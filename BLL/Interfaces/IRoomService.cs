using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTO;

namespace BLL.Interfaces
{
    public interface IRoomService
    {
        // Отримати всі номери (разом з назвами категорій)
        Task<IEnumerable<RoomDto>> GetAllRoomsAsync();

        // Отримати конкретний номер за ID
        Task<RoomDto> GetRoomByIdAsync(int id);

        // Створити новий номер
        Task CreateRoomAsync(RoomDto roomDto);

        // Оновити існуючий номер
        Task UpdateRoomAsync(RoomDto roomDto);

        // Змінити статус (ремонт)
        Task SetRoomStatusAsync(int id, bool isUnderMaintenance);
    }
}