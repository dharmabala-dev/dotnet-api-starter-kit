using ApiStarterX.Models;
using System.Threading.Tasks;

namespace ApiStarterX.Services
{
    public interface IAuthService
    {
        Task<LoginResponseModel> AuthenticateAsync(string username, string password);
        Task<UserModel?> GetUserByUsernameAsync(string username);
        Task<UserModel> CreateUserAsync(string username, string email, string role, string password); // Add this
    }
}
