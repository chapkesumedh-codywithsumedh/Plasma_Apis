using Plasma_Apis.Models;
using System.Text.Json.Serialization;

namespace Plasma_Apis.DTO_Models
{
    public class CalendarEventDto
    {
        public int Id { get; init; }
        public int SectorId { get; init; }
        public string SectorName { get; init; } = "";
        public int SubDivisionId { get; init; }
        public string SubDivisionName { get; init; } = "";
        public int? InchargeEmployeeId { get; init; }
        public string InchargeName { get; init; } = "";
        public List<EmployeeDto> Employees { get; init; } = new();
        public List<ActivityTypeWithSubsDto> Activities { get; init; } = new();
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public DateTime StartLocal { get; set; }
        public DateTime EndLocal { get; set; }


        public bool? Visited { get; set; }   // ⬅️ NEW


        // Optional revised dates; only populate when dates were changed
        public DateTime? RevisedStartUtc { get; set; }
        public DateTime? RevisedEndUtc { get; set; }
        public string Country { get; init; } = "";
        public string City { get; init; } = "";
        public EventStatus Status { get; set; }
        public string? Description { get; init; }


        //meeting inputs
        public int? MeetingsCompleted { get; set; }
        public string? CompaniesVisited { get; set; }
        public int? EnquiriesReceived { get; set; }
        public string? EnquiryComments { get; set; }
        public string? ActionPoints { get; set; }

    
        public List<string> Cities { get; init; } = new(); // ✅ new
    }
    public record EmployeeDto { public int Id { get; init; } public string Name { get; init; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = ""; }


}
