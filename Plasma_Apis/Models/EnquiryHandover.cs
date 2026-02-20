namespace Plasma_Apis.Models
{
    public class EnquiryHandover
    {
        public int Id { get; set; }
        public long EnquiryId { get; set; }  // ✅ changed int to long
        public string MarketingPIC { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        public string JobUpdate { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DashboardRawDataRecord? Enquiry { get; set; }
    }
}
