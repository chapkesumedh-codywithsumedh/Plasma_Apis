using Plasma_Apis.Models;

namespace Plasma_Apis.DTO_Models
{
    public class DashboardUploadedData
    {
        public long Id { get; set; }   // Identity PK

        public string FileName { get; set; } = null!;

        public DateTime UploadedOnUtc { get; set; }

        // optional
        public string? UploadedBy { get; set; }

        public ICollection<DashboardRawDataRecord> RawRecords { get; set; }
            = new List<DashboardRawDataRecord>();
    }
}
