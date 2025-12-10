using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTO
{
    public class InvoiceDto
    {
        public int BookingId { get; set; }
        public string GuestName { get; set; }
        public string RoomCategory { get; set; }
        public int NightsCount { get; set; }
        public decimal PricePerNight { get; set; }

        // Можливі додаткові штрафи або послуги
        public decimal AdditionalCharges { get; set; }

        public decimal TotalAmount { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
