using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Project_new.Repositories
{
    public class TokenRepository : ITokenGeneration
    {
        private readonly IConfiguration configuration;
        public TokenRepository(IConfiguration configuration) {
            this.configuration = configuration;
        }
        public string LoginUser(IdentityUser identityUser, List<string> roles)
        {
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Email, identityUser.Email),
        new Claim(ClaimTypes.Name, identityUser.UserName),
        new Claim(ClaimTypes.NameIdentifier, identityUser.Id)
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
