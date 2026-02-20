namespace Plasma_Apis.DTO_Models
{
    public class DashboardSummaryDto
    {

        public int TotalEnquiries { get; set; }
        public int NumberOfCompanies { get; set; }

        public int TotalAwardedJobs { get; set; }
        public int TotalEnquiriesLost { get; set; }
        public int TotalEnquiriesCancelled { get; set; }
        public int TotalEnquiriesYetToQuote { get; set; }
        public int next_followup { get; set; }
        public decimal TotalValueReceived { get; set; }
        public decimal TotalValueUnderFollowUps { get; set; }
        public decimal TotalValueAwarded { get; set; }
        public decimal TotalValueLost { get; set; }
        public decimal TotalValueCancelled { get; set; }

    }
}
public class EnquiryRangeDto
{
    public string Category { get; set; } = "";
    public int Total { get; set; }
    public decimal MinAed { get; set; }
    public decimal MaxAed { get; set; }
    public List<EnquiryCompanyDto> Companies { get; set; } = new();
}

public class EnquiryCompanyDto
{
    public string Name { get; set; } = "";
    public int Count { get; set; }
}
