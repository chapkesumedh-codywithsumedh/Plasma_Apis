namespace Plasma_Apis.DTO_Models
{
    public class ActivityTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } // e.g., "Meetings"
        public List<ActivitySubTypeDto> ActivitySubTypes { get; set; } = new List<ActivitySubTypeDto>();
    }

    public record ActivitySubDto { public int Id { get; init; } public string Name { get; init; } = ""; }

    public class ActivitySubTypeDto
    {
        public int Id { get; set; }

        public string Name { get; set; } // Name of the Activity SubType (e.g., meeting1, appointment2)
        public int ActivityTypeId { get; set; } // ID of the related ActivityType
    }

}

