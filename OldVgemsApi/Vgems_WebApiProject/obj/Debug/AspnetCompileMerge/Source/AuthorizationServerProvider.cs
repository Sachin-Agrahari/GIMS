using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace Vgems_WebApi
{
    public class AuthorizationServerProvider
    {
        private const string SecretKey = "JWTAuthenticationHIGHsecuredPasswordVVVp1OH7Xzyr";// Replace with a secure key
        public string GenerateToken(string username,string userRole , int expireMinutes = 60)
        {
            var symmetricKey = Encoding.UTF8.GetBytes(SecretKey);
            var tokenHandler = new JwtSecurityTokenHandler();

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, userRole),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var authSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(symmetricKey);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: "http://localhost/Vgems_WebApi", // Must match ValidIssuer
                audience: "http://localhost/Vgems_WebApi", // Must match ValidAudience
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                claims: authClaims,
                signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return tokenHandler.WriteToken(tokenDescriptor);
        }

        
    }
}