using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace Fridge_Management_System.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        [Required]
        public string RoleName { get; set; }
        [Required]
        public string RoleDescription { get; set; }
        public virtual ICollection<EmployeeRole> EmployeeRole { get; set; }
    }
}