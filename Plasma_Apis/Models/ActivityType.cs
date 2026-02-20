using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Plasma_Apis.Models
{
    public class ActivityType
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Name { get; set; } = "";

        public bool IsActive { get; set; } = true;
        public ICollection<ActvitySubtype> ActivitySubTypes { get; set; } = new List<ActvitySubtype>();
    }
}
