using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using TaskApi.Models;
using System.Security.Claims;

namespace TaskApi.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private ClaimsIdentity ConfigureClaimsIdentity(User user)
        {
            ClaimsIdentity claimsIdentity = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Name, user.Name ?? user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email.ToString()),
            });
            return claimsIdentity;
        }

        private SecurityTokenDescriptor DescribeTokenSpecification(User user, byte[] key)
        {
            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = ConfigureClaimsIdentity(user),
                Expires = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("Jwt:ExpirationMinutes")),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };
            return tokenDescriptor;
        }

        public AccessToken GenerateToken(User user)
        {
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            byte[] key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            SecurityTokenDescriptor tokenSpecificationDescriptor = DescribeTokenSpecification(user, key);
            SecurityToken securityToken = tokenHandler.CreateToken(tokenSpecificationDescriptor);
            string token = tokenHandler.WriteToken(securityToken);
            return new AccessToken(token, user.Name ?? user.Email, securityToken.ValidTo);
        }
    }
}
