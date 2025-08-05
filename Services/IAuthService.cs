using APIStarterX.Models;

namespace APIStarterX.Services
{
    public interface IAuthService
    {
        Task<LoginResponseModel?> Authenticate(LoginRequestModel request);
    }
}
