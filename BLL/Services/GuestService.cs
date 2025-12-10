using AutoMapper;
using BLL.DTO;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class GuestService : IGuestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GuestService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<GuestDto> GetGuestByPhoneAsync(string phoneNumber)
        {
            var guest = await _unitOfWork.Guests.GetByPhoneAsync(phoneNumber);
            return guest == null ? null : _mapper.Map<GuestDto>(guest);
        }

        public async Task<IEnumerable<BookingHistoryDto>> GetGuestHistoryAsync(int guestId)
        {
            // Перевіряємо, чи існує гість
            var guest = await _unitOfWork.Guests.GetByIdAsync(guestId);
            if (guest == null)
                throw new KeyNotFoundException("Гостя не знайдено.");

            var bookings = await _unitOfWork.Bookings.GetByGuestIdAsync(guestId);

            return _mapper.Map<IEnumerable<BookingHistoryDto>>(bookings);
        }

        public async Task<int> RegisterOrUpdateGuestAsync(GuestDto guestDto)
        {
            // Шукаємо гостя за телефоном
            var existingGuest = await _unitOfWork.Guests.GetByPhoneAsync(guestDto.Phone);

            if (existingGuest != null)
            {
                existingGuest.FirstName = guestDto.FirstName;
                existingGuest.LastName = guestDto.LastName;
                existingGuest.Email = guestDto.Email;

                _unitOfWork.Guests.Update(existingGuest);
                await _unitOfWork.SaveChangesAsync();

                return existingGuest.GuestId;
            }
            else
            {
                var newGuest = _mapper.Map<Guest>(guestDto);

                await _unitOfWork.Guests.AddAsync(newGuest);
                await _unitOfWork.SaveChangesAsync();

                return newGuest.GuestId;
            }
        }
    }
}