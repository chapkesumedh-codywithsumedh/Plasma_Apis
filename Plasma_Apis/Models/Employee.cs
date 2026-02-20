using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Name { get; set; } = "";


        // Foreign key reference to the Department
        public int DepartmentId { get; set; }  // Now a foreign key

        // Navigation property to Departmenta
        public Department Department { get; set; }

        //public bool IsActive { get; set; } = true; // ✅ REQUIRED

   

        public bool IsIncharge { get; set; } = false;
    }
}
