namespace ApiStarterX.Models
{
    public class UserRegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;  // Plain password input
        public string Role { get; set; } = "User";            // Optional, defaults to "User"
    }
}
