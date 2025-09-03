using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Fridge_Management_System.Models
{
    public class Employee
    {
        [Key, ForeignKey("User")]
        public int EmployeeID { get; set; }
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }
        [Required]
        [StringLength(50)]
        public string Email { get; set; }
        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        [Required]
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; } = true;
        [ForeignKey("Admin")]
        public int AdminID { get; set; }
        public virtual Admin Admin { get; set; }

        public virtual ICollection<EmployeeRole> EmployeeRole { get; set; }
        public virtual ICollection<AssignedServiceOrder> AssignedServiceOrder { get; set; }
        public virtual ICollection<PerformedServiceTask> GetPerformedServiceTask { get; set; }
        public string Role { get; set; }
        public IdentityUser User { get; set; }

    }
}
