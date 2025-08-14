using System.ComponentModel.DataAnnotations;

namespace ApiStarterX.Models
{
    public class LoginRequestModel
    {
        [Required] public string Username { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
    }
}
