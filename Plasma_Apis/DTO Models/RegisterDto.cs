using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.DTO_Models
{
    public class RegisterDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public int DepartmentId { get; set; }

        public string? Role { get; set; }   // Added
    }

}
