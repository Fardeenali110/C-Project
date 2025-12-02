using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MISWebPortal.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(100)]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; }

        // Navigation property
        public virtual ICollection<Employee> Employees { get; set; }
    }
}