namespace Plasma_Apis.DTO_Models
{
    public class StatusUpdateDto
    {
        public long Id { get; set; }
        public string? StatusUpdate { get; set; }
        public DateTime StatusUpdateDate { get; set; }
        public string? UpdatedBy { get; set; }
        public string? Remarks { get; set; }
    }
}
