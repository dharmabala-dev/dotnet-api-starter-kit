using ApiStarterX.Data;
using ApiStarterX.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ApiStarterX.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _ctx;
        private readonly IPasswordHasher _hasher;
        private readonly IConfiguration _cfg;

        public AuthService(AppDbContext ctx, IPasswordHasher hasher, IConfiguration cfg)
        {
            _ctx = ctx;
            _hasher = hasher;
            _cfg = cfg;
        }

        public async Task<LoginResponseModel> AuthenticateAsync(string username, string password)
        {
            var user = await _ctx.Users.SingleOrDefaultAsync(u => u.Username == username);
            if (user == null || !_hasher.Verify(password, user.PasswordHash))
                return null;  // Return null if login fails

            var jwt = _cfg.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim("UserId", user.Id.ToString()),
        new Claim(ClaimTypes.Role, user.Role)
    };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwt["ExpireMinutes"])), // Make sure key is "ExpireMinutes"
                signingCredentials: creds
            );

            return new LoginResponseModel
            {
                Username = user.Username,
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = token.ValidTo
            };
        }

        public async Task<UserModel> CreateUserAsync(string username, string email, string role, string password)
        {
            var user = new UserModel
            {
                Username = username,
                Email = email,
                Role = string.IsNullOrWhiteSpace(role) ? "User" : role,
                PasswordHash = _hasher.Hash(password)  // Hash password here
            };

            _ctx.Users.Add(user);
            await _ctx.SaveChangesAsync();
            return user;
        }


        public async Task<UserModel?> GetUserByUsernameAsync(string username)
            => await _ctx.Users.SingleOrDefaultAsync(u => u.Username == username);
    }
}
