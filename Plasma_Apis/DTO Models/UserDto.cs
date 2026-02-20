namespace Plasma_Apis.DTO_Models
{
    public sealed class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
    }

}
