using System.ComponentModel.DataAnnotations.Schema;

namespace Plasma_Apis.Models
{
 
    public class StatusUpdateHistory
    {
        public long Id { get; set; }
        public long EnquiryId { get; set; }

        public string? StatusUpdate { get; set; }
        public DateTime StatusUpdateDate { get; set; }

        public string? UpdatedBy { get; set; }
        public string? Remarks { get; set; }

        public DashboardRawDataRecord? Enquiry { get; set; }
    }
}