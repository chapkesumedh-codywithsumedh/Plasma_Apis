namespace Plasma_Apis.DTO_Models
{
    public class AuthResponseDto
    {

        public string Token { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string Role { get; set; } = default!;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
