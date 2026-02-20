using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.Models
{
    public class Department
    {

        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
