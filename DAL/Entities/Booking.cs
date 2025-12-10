using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    [Table("BOOKINGS")]
    public class Booking
    {
        [Key]
        [Column("booking_id")]
        public int BookingId { get; set; }

        [Column("room_id")]
        public int RoomId { get; set; }

        [Column("guest_id")]
        public int GuestId { get; set; }

        [Required]
        [Column("check_in_date")]
        [Display(Name = "Дата заїзду")]
        public DateTime CheckInDate { get; set; }

        [Required]
        [Column("check_out_date")]
        [Display(Name = "Дата виїзду")]
        public DateTime CheckOutDate { get; set; }

        [Required]
        [Column("status")]
        [Display(Name = "Статус")]
        public BookingStatus Status { get; set; }

        [Required]
        [Column("total_price", TypeName = "decimal(18, 2)")]
        [Display(Name = "Фіксована сума угоди")]
        public decimal TotalPrice { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Many Bookings belong to One Room
        [ForeignKey(nameof(RoomId))]
        public virtual Room Room { get; set; }

        // Many Bookings belong to One Guest
        [ForeignKey(nameof(GuestId))]
        public virtual Guest Guest { get; set; }
    }
}
public enum BookingStatus
{
    Reserved = 1,
    CheckedIn = 2,
    CheckedOut = 3,
    Cancelled = 4
}