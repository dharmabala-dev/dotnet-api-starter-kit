using APIStarterX.Data;
using APIStarterX.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APIStarterX.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        public JwtService(IConfiguration configuration, AppDbContext context, IPasswordHasher passwordHasher) 
        { 
            _configuration = configuration;
            _context = context;
            _passwordHasher = passwordHasher;
        }
        public async Task<LoginResponseModel?> Authenticate(LoginRequestModel request)
        {
            if(string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
            {
                return null;
            }
            var isAdmin = request.Equals(new LoginRequestModel("admin@psiog.com", "Psiog@123"));
            var user = await _context.DeveloperModel.FirstOrDefaultAsync(user => user.Email == request.UserName);
            bool userVerified = false;
            if (user != null)
            {
                userVerified = _passwordHasher.Verify(request.Password, user.Password);
                if (!userVerified)
                {
                    return null;
                }
            }
            else if (!isAdmin)
            {
                return null;
            }
            var issuer = _configuration["JwtConfig:Issuer"];
            var audience = _configuration["JwtConfig:Audience"];
            var key = _configuration["JwtConfig:Key"];
            var tokenValidityMins = _configuration.GetValue<int>("JwtConfig:TokenValidityMins");
            var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(tokenValidityMins);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Name, request.UserName),
                    new Claim("Role", isAdmin ? "Admin" : user.Role)
                }),
                Expires = tokenExpiryTimeStamp,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
                    SecurityAlgorithms.HmacSha512Signature),
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);

            return new LoginResponseModel
            {
                AccessToken = accessToken,
                UserName = request.UserName,
                ExpiresIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.UtcNow).TotalSeconds
            };
        }
    }
}
