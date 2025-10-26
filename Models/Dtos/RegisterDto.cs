namespace Autenthication.Models.Dtos{
    public record RegisterDto
    {
        public string Email { get; init; }

        public string Username { get; init; }
        public string Password { get; init; }
        
        public string Role { get; set; } = "User";
    }
}