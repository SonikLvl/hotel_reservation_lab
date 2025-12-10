using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTO
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int Floor { get; set; }

        // Flattening: Ми "витягуємо" дані з пов'язаної таблиці категорій, щоб фронтенду не треба було робити додатковий запит.
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal CurrentPrice { get; set; }
    }
}
