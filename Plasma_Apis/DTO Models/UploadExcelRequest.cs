using System.ComponentModel.DataAnnotations;

namespace Plasma_Apis.DTO_Models
{
    public class UploadExcelRequest
    {
        [Required]
        public IFormFile ExcelFile { get; set; } = default!;
    }
}
