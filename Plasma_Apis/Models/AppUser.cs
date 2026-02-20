using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.Models
{
    public class AppUser
    {
        [Key]

        public int Id { get; set; }

        /// <summary>
        /// Unique username or email for login
        /// </summary>
        public string Username { get; set; }

        public string Email { get; set; }

        /// <summary>
        /// Hashed password (never store plain passwords)
        /// </summary>
        public string? PasswordHash { get; set; }

        /// <summary>
        /// Role (e.g., Admin, Employee, Manager)
        /// </summary>
        public string Role { get; set; } = "Employee";

        public int? DepartmentId { get; set; } // Use DepartmentId here (foreign key)

        /// <summary>
        /// Navigation to Employee profile details
        /// </summary>
        public Employee? Employee { get; set; }
        public int? EmployeeId { get; set; }
        // 🔗 Link to central auth user id (from JWT "sub")
        //public int? CentralUserId { get; set; }
        public Department Department { get; set; }
        public int? InchargeEmployeeId { get; set; }
    }
}
