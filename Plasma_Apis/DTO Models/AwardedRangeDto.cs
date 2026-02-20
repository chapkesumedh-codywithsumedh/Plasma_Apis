namespace Plasma_Apis.DTO_Models
{
    public class AwardedRangeDto
    {
        public string Category { get; set; } = "";
        public decimal MinAed { get; set; }
        public decimal MaxAed { get; set; }
        public int TotalCount { get; set; }
        public decimal TotalValue { get; set; }
        public DateTime EnquiryDate { get; set; } // Enquiry Date
    }
}


