namespace Plasma_Apis.DTO_Models
{
    public class CreateHandoverDto
    {

        public string AssignedTo { get; set; } = string.Empty;
        public string JobUpdate { get; set; } = string.Empty;
    }

    public class HandoverResponseDto
    {
        public int Id { get; set; }
        public long EnquiryId { get; set; }
        public string MarketingPIC { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        public string JobUpdate { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Marketing_In_Charge { get; set; } = string.Empty;  // ✅ new
    }
}
