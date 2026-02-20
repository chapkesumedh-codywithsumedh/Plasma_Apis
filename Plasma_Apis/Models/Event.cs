using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.Models
{
    public class Event
    {

        public class EventEmployee
        {
            public int CalendarEventId { get; set; }
            public CalendarEvent CalendarEvent { get; set; } = null!;
            public int EmployeeId { get; set; }
            public Employee Employee { get; set; } = null!;
            public string EmployeeName { get; set; } // snapshot name


        }

        // Event ↔ ActivityType (multi-select of high-level types: meetings, appointments, ...)
        public class EventActivityType
        {
            public int CalendarEventId { get; set; }
            public CalendarEvent CalendarEvent { get; set; } = null!;
            public string ActivityTypeName { get; set; } // snapshot name
            public int ActivityTypeId { get; set; }
            public ActivityType ActivityType { get; set; } = null!;
            public ICollection<EventActivitySubType> SubTypes { get; set; } = new List<EventActivitySubType>(); 
        }

        // Event ↔ ActivitySubType (multi-select of subtypes: meeting1, meeting2, ...)
        public class EventActivitySubType
        {
            public int CalendarEventId { get; set; }
            public int ActivityTypeId { get; set; }

            public string ActivitySubTypeName { get; set; } // snapshot name
            public int ActivitySubTypeId { get; set; }
            public EventActivityType CalendarEventActivity { get; set; } = null!;
            public ActvitySubtype ActivitySubType { get; set; } = null!; // ✅ fixed name
        }

        // Event ↔ Sector (multi-select)
        public class EventSector
        {
            [Key] public int Id { get; set; }
            public int EventId { get; set; }
            public int SectorId { get; set; }
        }

        // Event ↔ SubDivision (multi-select)
        public class EventSubDivision
        {
            [Key] public int Id { get; set; }
            public int EventId { get; set; }
            public int SubDivisionId { get; set; }
        }
    }
}
