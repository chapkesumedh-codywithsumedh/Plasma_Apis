namespace Plasma_Apis.DTO_Models
{
    public class CompanyEnquiryRowDto
    {
        public long Id { get; set; }

        public DateTime? EnquiryReceivedDate { get; set; }   // Enquiry_Date
        public string ClientName { get; set; } = "";
        public string ContactPerson { get; set; } = "";
        public string Scope { get; set; } = "";              // Description or Brief_Of_Job
        public decimal EnquiryValueAed { get; set; }          // Amount_AED
        public DateTime? SubmissionDeadline { get; set; }     // expected_date (or whichever you use)
        public string Status { get; set; } = "";
        public string MarketingPIC { get; set; } = "";        // Marketing_In_Charge
        public string QuotationPIC { get; set; } = "";
        public string BookNo { get; set; }  // Add Book No
        public string Country { get; set; } // Add Country

        public string? Client_Type { get; set; }
        public string ContactNumber { get; set; } // Add Contact Number
        public string Email { get; set; } // Add Email
        public DateTime? NextFollowup { get; set; }  // ✅ NEW
        public string Remarks { get; set; } = "";    // ✅ NEW
        public string Branch { get; set; } = "";

        public string? FoNumber { get; set; }
        public string? StatusUpdate { get; set; }    // ✅ NEW
        public DateTime? StatusUpdateDate { get; set; }  // ✅ NEW
        public List<StatusUpdateDto>? StatusUpdates { get; set; }  // ✅ NEW - list of all updates
    }

}
public class CompanyEnquiryUpdateDto
{
    public DateTime? EnquiryReceivedDate { get; set; }
    public string? ClientName { get; set; }
    public string? Client_Type { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? Scope { get; set; }
    public decimal? EnquiryValueAed { get; set; }
    public DateTime? SubmissionDeadline { get; set; }
    public string? Status { get; set; }
    public string? MarketingPIC { get; set; }

    public DateTime? NextFollowup { get; set; }  // ✅ NEW
    public string Remarks { get; set; } = "";    // ✅ NEW
    public string QuotationPIC { get; set; } = "";
    public string? FoNumber { get; set; }

 
    public string? StatusUpdate { get; set; }   // ✅ NEW
    public string? UpdatedBy { get; set; }

}