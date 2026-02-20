using Plasma_Apis.Models;
using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.DTO_Models
{
    public class CalendarEventCreateDto
    {
        [Range(1, int.MaxValue)]
        public int SectorId { get; set; }

        [Range(1, int.MaxValue)]
        public int SubDivisionId { get; set; }

        public int? InchargeEmployeeId { get; set; }

        public List<int> EmployeeIds { get; set; } = new();
        public List<ActivitySelectionDto> Activities { get; set; } = new();

        public DateTimeOffset StartUtc { get; set; }
        public DateTimeOffset EndUtc { get; set; }

        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public List<string>? Cities { get; set; } = new(); // ✅ new
        public bool ReplaceCities { get; set; } = false;
        public EventStatus Status { get; set; }
        public string? Description { get; set; }

        public bool? Visited { get; set; }

        //meeting inputs

        public int? MeetingsCompleted { get; set; }
        public string? CompaniesVisited { get; set; }
        public int? EnquiriesReceived { get; set; }
        public string? EnquiryComments { get; set; }
        public string? ActionPoints { get; set; }
    }

    // No type changes; inherit as-is
    public class CalendarEventUpdateDto : CalendarEventCreateDto {

        public new List<ActvitySubtype> Activities { get; set; } = new();
    }

}

