namespace Plasma_Apis.DTO_Models
{
    public class ActivityTypeWithSubsDto
    {
        public int ActivityTypeId { get; set; }
        public string ActivityTypeName { get; set; } = "";
        public List<ActivitySubDto> SubTypes { get; set; } = new();
    }
}
