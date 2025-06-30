using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace APIStarterX.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService) =>
            _jwtService = jwtService;

        [AllowAnonymous]
        [HttpPost("token")]
        public async Task<ActionResult<LoginResponseModel>> Login(LoginRequestModel request)
        {
            Log.Information("Authenticating user");
            var result = await _jwtService.Authenticate(request);
            if (result == null)
            {
                Log.Error("{@RequestName}: Invalid credentials [{@DateTimeUtc}]",
                    "Get token API", DateTime.UtcNow);
                return Unauthorized();
            }
            return result;
        }
    }
}
