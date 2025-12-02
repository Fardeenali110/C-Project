using MISWebPortal.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MISWebPortal.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(10)]
        public string Gender { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DOB { get; set; }

        [ForeignKey("Department")]
        [Display(Name = "Department")]
        public int DepartmentID { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active";

        // Navigation property
        public virtual Department Department { get; set; }
    }
}