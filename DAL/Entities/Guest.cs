using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    [Table("GUESTS")]
    public class Guest
    {
        [Key]
        [Column("guest_id")]
        public int GuestId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("first_name")]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("last_name")]
        public string LastName { get; set; }

        [Phone]
        [MaxLength(20)]
        [Column("phone")]
        public string Phone { get; set; }

        [EmailAddress]
        [MaxLength(150)]
        [Column("email")]
        public string Email { get; set; }

        // One Guest makes many Bookings
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
