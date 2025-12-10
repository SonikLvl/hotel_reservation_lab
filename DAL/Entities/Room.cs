using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    [Table("ROOMS")]
    public class Room
    {
        [Key]
        [Column("room_id")]
        public int RoomId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("room_number")]
        [Display(Name = "Номер кімнати")]
        public string RoomNumber { get; set; }

        [Column("category_id")]
        [Display(Name = "Зв'язок з категорією")]
        public int CategoryId { get; set; }

        [Column("floor")]
        public int Floor { get; set; }
        
        [Column("is_under_maintenance")]
        public bool IsUnderMaintenance { get; set; } = false;

        // Many Rooms belong to One Category
        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }

        // One Room has many Bookings
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
