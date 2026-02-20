using Plasma_Apis.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Plasma_Apis.DTO_Models
{
    public class ActivitySelectionDto
    {

        [JsonPropertyName("activityTypeId")]
        public int ActivityTypeId { get; set; }

        [JsonPropertyName("subTypeIds")]
        public List<int> SubTypeIds { get; set; } = new();
    }
}
