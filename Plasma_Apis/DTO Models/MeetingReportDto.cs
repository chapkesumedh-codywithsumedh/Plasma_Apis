namespace Plasma_Apis.DTO_Models
{
    public class MeetingReportDto
    {
        public int Id { get; set; }

        public DateTimeOffset Date { get; set; }

        public DateTimeOffset StartUtc { get; set; }
        public DateTimeOffset EndUtc { get; set; }

        public string Country { get; set; } = string.Empty;
        public List<string> Cities { get; set; } = new();

        public string Activities { get; set; } = string.Empty;

        public int? MeetingsCompleted { get; set; }
        public string? CompaniesVisited { get; set; }
        public int? EnquiriesReceived { get; set; }
        public string? EnquiryComments { get; set; }
        public string? ActionPoints { get; set; }
    }
}
