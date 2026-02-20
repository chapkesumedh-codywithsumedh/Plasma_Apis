namespace Plasma_Apis.DTO_Models
{
    public class EmplyeeDto
    {


        public int Id { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        //public string Phone { get; set; } = "";

        //public bool IsActive { get; set; } = true; // ✅ ADD THIS

        public string? Role { get; set; } = "";
    }
}
