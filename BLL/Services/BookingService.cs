using AutoMapper;
using BLL.DTO;
using BLL.Interfaces;
using DAL.Entities;    
using DAL.Interfaces;  

namespace BLL.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoomDto>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, int? categoryId = null)
        {
            // Валідація дат
            if (checkIn >= checkOut)
                throw new ArgumentException("Дата виїзду повинна бути пізніше дати заїзду.");

            // Отримуємо всі номери (або фільтруємо за категорією на рівні БД)
            IEnumerable<Room> rooms;
            if (categoryId.HasValue)
            {
                rooms = await _unitOfWork.Rooms.GetRoomsByCategoryAsync(categoryId.Value);
            }
            else
            {
                rooms = await _unitOfWork.Rooms.GetAllWithCategoriesAsync();
            }

            // Фільтруємо зайняті 
            var availableRooms = new List<Room>();

            foreach (var room in rooms)
            {
                var conflicts = await _unitOfWork.Bookings
                    .GetConflictingBookingsAsync(room.RoomId, checkIn, checkOut);

                if (!conflicts.Any())
                {
                    availableRooms.Add(room);
                }
            }

            return _mapper.Map<IEnumerable<RoomDto>>(availableRooms);
        }

        public async Task<BookingResultDto> CreateReservationAsync(CreateBookingDto bookingData)
        {
            // Створюємо відразу зі статусом Reserved
            return await CreateBookingInternalAsync(bookingData, BookingStatus.Reserved);
        }

        public async Task<BookingResultDto> CheckInGuestAsync(CreateBookingDto checkInData)
        {
            // Створюємо відразу зі статусом CheckedIn
            return await CreateBookingInternalAsync(checkInData, BookingStatus.CheckedIn);
        }

        public async Task ConfirmCheckInAsync(int bookingId)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);

            if (booking == null)
                throw new KeyNotFoundException($"Бронювання з ID {bookingId} не знайдено.");

            if (booking.Status != BookingStatus.Reserved)
                throw new InvalidOperationException("Підтвердити заїзд можна тільки для активної броні (Reserved).");

            // Зміна статусу
            booking.Status = BookingStatus.CheckedIn;

            _unitOfWork.Bookings.Update(booking);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<InvoiceDto> CheckOutGuestAsync(int bookingId)
        {
            // Завантажуємо бронювання разом з кімнатою та категорією (для цін)
            var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);

            if (booking == null)
                throw new KeyNotFoundException("Бронювання не знайдено.");

            if (booking.Status != BookingStatus.CheckedIn)
                throw new InvalidOperationException("Виселити можна тільки гостей, які зараз проживають (CheckedIn).");

            var room = await _unitOfWork.Rooms.GetRoomWithCategoryAsync(booking.RoomId);

            // Логіка виселення
            booking.Status = BookingStatus.CheckedOut;
            booking.CheckOutDate = DateTime.UtcNow; 

            _unitOfWork.Bookings.Update(booking);
            await _unitOfWork.SaveChangesAsync();

            var invoice = new InvoiceDto
            {
                BookingId = booking.BookingId,
                GuestName = $"{booking.Guest?.FirstName} {booking.Guest?.LastName}" ?? "Гість",
                RoomCategory = room.Category.Name,
                PricePerNight = room.Category.PricePerNight,
                NightsCount = (booking.CheckOutDate - booking.CheckInDate).Days,
                TotalAmount = booking.TotalPrice, 
                GeneratedAt = DateTime.UtcNow,
                AdditionalCharges = 0 // можна додати логіку міні-бару або штрафів
            };

            return invoice;
        }

        public async Task CancelBookingAsync(int bookingId)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);

            if (booking == null)
                throw new KeyNotFoundException("Бронювання не знайдено.");

            if (booking.Status == BookingStatus.CheckedOut)
                throw new InvalidOperationException("Не можна скасувати вже завершене проживання.");

            booking.Status = BookingStatus.Cancelled;

            _unitOfWork.Bookings.Update(booking);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task<BookingResultDto> CreateBookingInternalAsync(CreateBookingDto dto, BookingStatus initialStatus)
        {
            // Валідація
            if (dto.CheckInDate >= dto.CheckOutDate)
                return new BookingResultDto { IsSuccess = false, Message = "Дата заїзду має бути раніше дати виїзду." };

            // Перевірка доступності
            var conflicts = await _unitOfWork.Bookings
                .GetConflictingBookingsAsync(dto.RoomId, dto.CheckInDate, dto.CheckOutDate);

            if (conflicts.Any())
                return new BookingResultDto { IsSuccess = false, Message = "Цей номер вже зайнятий на обрані дати." };

            // Отримання даних про кімнату (ціна)
            var room = await _unitOfWork.Rooms.GetRoomWithCategoryAsync(dto.RoomId);
            if (room == null)
                return new BookingResultDto { IsSuccess = false, Message = "Номер не існує." };

            // Розрахунок вартості
            int nights = (dto.CheckOutDate - dto.CheckInDate).Days;
            // Якщо менше 1 доби, рахуємо як 1
            if (nights < 1) nights = 1;

            decimal totalPrice = nights * room.Category.PricePerNight;

            // Створення сутності
            var newBooking = new Booking
            {
                RoomId = dto.RoomId,
                GuestId = dto.GuestId,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                Status = initialStatus,
                TotalPrice = totalPrice,
                CreatedAt = DateTime.UtcNow
            };

            // Збереження
            await _unitOfWork.Bookings.AddAsync(newBooking);
            await _unitOfWork.SaveChangesAsync(); // Транзакція комітиться тут

            // Повернення результату
            return new BookingResultDto
            {
                IsSuccess = true,
                BookingId = newBooking.BookingId,
                TotalEstimatedPrice = totalPrice,
                Message = initialStatus == BookingStatus.Reserved
                    ? "Бронювання успішно створено."
                    : "Заселення успішно виконано."
            };
        }
    }
}