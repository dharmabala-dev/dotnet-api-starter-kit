using ApiStarterX.Models;
using ApiStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ApiStarterX.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;
        private readonly IAuthService _auth;
        private readonly IPasswordHasher _hasher;

        public AuthController(IJwtService jwtService, IAuthService auth, IPasswordHasher hasher)
        {
            _jwtService = jwtService;
            _auth = auth;
            _hasher = hasher;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestModel request)
        {
            // Check user from DB
            var user = await _auth.GetUserByUsernameAsync(request.Username);
            if (user == null || !_hasher.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            // Generate JWT token with actual DB user info
            var token = _jwtService.GenerateToken(user.Id.ToString(), user.Role);

            return Ok(new
            {
                token,
                username = user.Username,
                role = user.Role
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { message = "Username and password required" });

            var exists = await _auth.GetUserByUsernameAsync(request.Username);
            if (exists != null)
                return BadRequest(new { message = "User already exists" });

            var created = await _auth.CreateUserAsync(
                request.Username,
                request.Email,
                request.Role,
                request.Password
            );

            return Ok(new { message = "User registered", userId = created.Id });
        }
        [HttpGet("whoami")]
        [Authorize]
        public IActionResult WhoAmI()
        {
            var nameId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            var all = User.Claims.Select(c => new { c.Type, c.Value });
            return Ok(new { nameId, role, claims = all });
        }




    }
}
