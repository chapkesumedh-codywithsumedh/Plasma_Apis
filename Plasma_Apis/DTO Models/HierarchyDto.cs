namespace Plasma_Apis.DTO_Models
{
    public class HierarchyDto
    {
        public int EpicId { get; set; }
        public string EpicName { get; set; }
        public List<DepartmentNode> Departments { get; set; } = new();
    }

    public class DepartmentNode
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public List<SubDivisionNode> SubDivisions { get; set; } = new();
    }

    public class SubDivisionNode
    {
        public int SubDivisionId { get; set; }
        public string SubDivisionName { get; set; }
        public string? InchargeName { get; set; }
        public List<EmployeeNode> Employees { get; set; } = new();
    }

    public class EmployeeNode
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string? Phone { get; set; }
    }
}
