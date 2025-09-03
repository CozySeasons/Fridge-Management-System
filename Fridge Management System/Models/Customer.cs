using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Fridge_Management_System.Models
{
    public class Customer
    {
        [Key, ForeignKey("User")]
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Customer Name is required")]
        public string? FirtsName { get; set; }

        public string? lastName { get; set; }

        public string? Email { get; set; }

        public string? Address { get; set; }
        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        [ForeignKey("Admin")]
        public int AdminID { get; set; }
        public virtual Admin Admin { get; set; }

        public virtual ICollection<ServiceOrder> ServiceOrder { get; set; }
    }
}
