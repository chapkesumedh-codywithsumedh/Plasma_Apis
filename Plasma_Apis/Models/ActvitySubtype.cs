using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.Models
{
    public class ActvitySubtype
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Name { get; set; } = "";

        // keep only scalar reference (no FK constraint)
        public int ActivityTypeId { get; set; }

        public ActivityType ActivityType { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
