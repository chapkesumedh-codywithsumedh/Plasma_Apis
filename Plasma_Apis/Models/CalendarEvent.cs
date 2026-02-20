using Plasma_Apis.DTO_Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using static Plasma_Apis.Models.Event;

namespace Plasma_Apis.Models
{
    public class CalendarEvent
    {
        public int Id { get; set; }

        public int SectorId { get; set; }
        public string SectorName { get; set; } = ""; // ✅ added


        public int SubDivisionId { get; set; }
        public string SubDivisionName { get; set; } = ""; // ✅ added

        public int? InchargeEmployeeId { get; set; }
        public string InchargeName { get; set; } = ""; // ✅ added


        public bool? Visited { get; set; }   // ⬅️ NEW (nullable)

        [NotMapped]
        public DateTimeOffset StartLocal =>
            TimeZoneInfo.ConvertTime(StartUtc, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

        [NotMapped]
        public DateTimeOffset EndLocal =>
            TimeZoneInfo.ConvertTime(EndUtc, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
        // ✅ Store in DB as datetimeoffset
        public DateTimeOffset StartUtc { get; set; }
        public DateTimeOffset EndUtc { get; set; }

        public string Country { get; set; } = "";
        // ✅ old single city (keep if you want backward compatibility)
        public string City { get; set; } = "";

        // ✅ new multiple cities stored as JSON
        public string CitiesJson { get; set; } = "[]";
        [NotMapped]
        public List<string> Cities
        {
            get
            {
                if (string.IsNullOrWhiteSpace(CitiesJson))
                    return new List<string>(); // return empty list if null/empty

                try
                {
                    return JsonSerializer.Deserialize<List<string>>(CitiesJson) ?? new List<string>();
                }
                catch
                {
                    return new List<string>(); // fallback in case JSON is corrupted
                }
            }
            set
            {
                CitiesJson = JsonSerializer.Serialize(value ?? new List<string>());
            }
        }


        public EventStatus Status { get; set; }
        public string? Description { get; set; }

        // Navigation properties (optional, still useful for querying if needed)
        public Sector Sector { get; set; } = null!;
        public SubDivision SubDivision { get; set; } = null!;
        public Employee InchargeEmployee { get; set; } = null!;



       // Meeting inputs
        public int? MeetingsCompleted { get; set; }
        public string? CompaniesVisited { get; set; }
        public int? EnquiriesReceived { get; set; }
        public string? EnquiryComments { get; set; }
        public string? ActionPoints { get; set; }

        public ICollection<EventEmployee> EventEmployees { get; set; } = new List<EventEmployee>();
        public ICollection<EventActivityType> EventActivities { get; set; } = new List<EventActivityType>();


    }
}
