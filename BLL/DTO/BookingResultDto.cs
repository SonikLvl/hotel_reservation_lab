using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTO
{
    public class BookingResultDto
    {
        public int BookingId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; } // Напр: "Успішно заброньовано" або "Номер вже зайнятий"
        public decimal TotalEstimatedPrice { get; set; }
    }
}
