    namespace Plasma_Apis.Models
    {
        public class DashboardRawDataRecord
        {
            public long Id { get; set; }
 
            public string? No { get; set; }
            public string? Company { get; set; }
            public string? Subdivision { get; set; }
            public DateTime? Enquiry_Date { get; set; }
            public string? Enq_Type { get; set; }
            public string? Probability_Of_Job { get; set; }
            public string? Book_No { get; set; }
            public string? Client_Name { get; set; }
            public string? Area { get; set; }
            public string? City { get; set; }
            public string? Country { get; set; }
            public string? Client_Type { get; set; }
            public string? Client_Type_Based_On_Enq { get; set; }
            public string? Contact_Person { get; set; }
            public string? Designation { get; set; }
            public string? Contact_Number { get; set; }
            public string? Email { get; set; }

            public string? Is_International { get; set; }
            public string? New_Client { get; set; }

            public string? Mod_Of_Comm { get; set; }
            public string? Received_By_Written { get; set; }
            public string? Person_In_Charge { get; set; }
            public string? Marketing_In_Charge { get; set; }
            public string? Project_Vessel_Name { get; set; }
            public string? Brief_Of_Job { get; set; }
            public string? Description { get; set; }
            public string? Job_Location_Type { get; set; }
            public string? Job_Location_Country { get; set; }
            public string? Job_Location_Place { get; set; }
            public string? Activity { get; set; }
            public string? Class_1 { get; set; }
            public string? Class_2 { get; set; }
            public string? Remarks { get; set; }

            public DateTime? Status_Date { get; set; }
            public decimal? Amount { get; set; }
            public string? Currency { get; set; }
            public decimal? Rate { get; set; }
            public decimal? Amount_AED { get; set; }
            public decimal? Estimated_Amount { get; set; }
            public string? Status { get; set; }
            public string? Reason { get; set; }
            public string? Status_Remarks { get; set; }
            public string? Job_No { get; set; }
            public DateTime? Job_Order_Date { get; set; }

            public string? sub_category { get; set; }
     
            public string? originating_company { get; set; }
            public DateTime? next_followup { get; set; }

            public string? main_category { get; set; }
            public string? is_msa_client { get; set; }
            public string? is_client_competitor { get; set; }
            public string? division { get; set; }

            public DateTime? expected_date { get; set; }
            public string? Quoted { get; set; }
            public long? Source_Upload_Id { get; set; }

    

        public ICollection<StatusUpdateHistory>? StatusUpdates { get; set; }
    }

    }
