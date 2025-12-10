using AutoMapper;
using BLL.DTO;
using DAL.Entities;

namespace BLL.Profiles
{
    public class HotelProfile : Profile
    {
        public HotelProfile()
        {
            // Room -> RoomDto
            CreateMap<Room, RoomDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.RoomId))
                .ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.RoomNumber))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.CurrentPrice, opt => opt.MapFrom(src => src.Category.PricePerNight));

            // RoomDto -> Room (для створення)

            CreateMap<RoomDto, Room>()
                .ForMember(dest => dest.RoomNumber, opt => opt.MapFrom(src => src.Number))
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.Id))
                // Ігноруємо навігаційні властивості, бо ми передаємо тільки Foreign Key (CategoryId)
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Bookings, opt => opt.Ignore());

            // Mapping для історії бронювань
            CreateMap<Booking, BookingHistoryDto>()
                .ForMember(dest => dest.RoomNumber, opt => opt.MapFrom(src => src.Room.RoomNumber))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString())) // Enum в String
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice));

            // Guest <-> GuestDto
            CreateMap<Guest, GuestDto>().ReverseMap();

            // Category <-> CategoryDto
            CreateMap<Category, CategoryDto>().ReverseMap();
        }
    }
}
