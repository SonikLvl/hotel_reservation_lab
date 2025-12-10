using AutoMapper;
using BLL.DTO;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace BLL.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RoomService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoomDto>> GetAllRoomsAsync()
        {
            // Використовуємо метод репозиторію, який підтягує Category (Include)
            var rooms = await _unitOfWork.Rooms.GetAllWithCategoriesAsync();

            // Конвертуємо Entity -> DTO
            return _mapper.Map<IEnumerable<RoomDto>>(rooms);
        }

        public async Task<RoomDto> GetRoomByIdAsync(int id)
        {
            var room = await _unitOfWork.Rooms.GetRoomWithCategoryAsync(id);

            if (room == null)
                throw new KeyNotFoundException($"Номер з ID {id} не знайдено.");

            return _mapper.Map<RoomDto>(room);
        }

        public async Task CreateRoomAsync(RoomDto roomDto)
        {
            // Валідація: перевіряємо, чи існує така категорія
            var category = await _unitOfWork.Categories.GetByIdAsync(roomDto.CategoryId);
            if (category == null)
                throw new ArgumentException("Вказана категорія не існує.");

            // Мапимо DTO в Entity
            // AutoMapper автоматично проігнорує поля CategoryName/Price, бо їх немає в таблиці Rooms
            var roomEntity = _mapper.Map<Room>(roomDto);

            await _unitOfWork.Rooms.AddAsync(roomEntity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateRoomAsync(RoomDto roomDto)
        {
            // Отримуємо сутність з БД, щоб EF Core її "бачив" (Tracked entity)
            var existingRoom = await _unitOfWork.Rooms.GetByIdAsync(roomDto.Id);

            if (existingRoom == null)
                throw new KeyNotFoundException($"Номер з ID {roomDto.Id} не знайдено.");

            // Оновлюємо поля
            existingRoom.RoomNumber = roomDto.Number;
            existingRoom.Floor = roomDto.Floor;
            existingRoom.CategoryId = roomDto.CategoryId;

            // Маркуємо як змінену
            _unitOfWork.Rooms.Update(existingRoom);

            // Зберігаємо
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task SetRoomStatusAsync(int id, bool isUnderMaintenance)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);

            if (room == null)
                throw new KeyNotFoundException($"Номер з ID {id} не знайдено.");


            room.IsUnderMaintenance = isUnderMaintenance; 

            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}