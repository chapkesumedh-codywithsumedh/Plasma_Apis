using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.DTO_Models
{
    public class PlanningDto
    {
      
    
        public class EpicDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = default!;
        }

        public class DepartmentactivtyDto
        {
            public string Name { get; set; } = string.Empty;
            public int ActivityCategoryId { get; set; }

        }
        public class SubDivisionDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = default!;
            public int DepartmentId { get; set; }
            public int? InchargeId { get; set; }
        }
    }

}

