namespace Plasma_Apis.DTO_Models
{
    public class TodayEventDto
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }

        // Nullable ActivityType as it could potentially be null
        public string? ActivityType { get; set; }

        // Nullable Department and SubDivision, as they can be optional
        public string? Department { get; set; }
        public string? SubDivision { get; set; }

        public string? Status { get; set; }
        public string? Description { get; set; }
    }

}
