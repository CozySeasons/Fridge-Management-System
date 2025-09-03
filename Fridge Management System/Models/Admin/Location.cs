using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fridge_Management_System.Models
{
    public class Location
    {
        [Key]
        public int LocationId { get; set; }
        [Required]
        [StringLength(50)]
        public string LocationName { get; set; }
        [Required]
        [StringLength(100)]
        public string Address { get; set; }

        [ForeignKey("Admin")]
        public int AdminID { get; set; }
        public virtual Admin Admin { get; set; }

        public virtual ICollection<FridgeUnits> FridgeUnits { get; set; }
    }
}
