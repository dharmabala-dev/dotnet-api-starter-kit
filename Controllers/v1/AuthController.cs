using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace APIStarterX.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/auth")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) =>
            _authService = authService;

        [AllowAnonymous]
        [HttpPost("token")]
        public async Task<ActionResult<LoginResponseModel>> Login(LoginRequestModel request)
        {
            Log.Information("Authenticating user");
            var result = await _authService.Authenticate(request);

            if (result == null)
            {
                return Unauthorized();
            }

            return Ok(result);
        }
    }
}
