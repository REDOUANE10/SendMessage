using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;



namespace MonApiCore
{
    public class JwtAuthManager
    {
        public string GenerateToken(string userId, string role, string secret)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, userId),
            new Claim(ClaimTypes.Role, role),
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}