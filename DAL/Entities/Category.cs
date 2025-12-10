using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    [Table("CATEGORIES")]
    public class Category
    {
        [Key]
        [Column("category_id")]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("name")]
        [Display(Name = "Назва")]
        public string Name { get; set; }

        [Required]
        [Column("price_per_night", TypeName = "decimal(18, 2)")]
        [Display(Name = "Ціна за добу")]
        public decimal PricePerNight { get; set; }

        [Column("description")]
        public string Description { get; set; }

        // One Category has many Rooms
        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
