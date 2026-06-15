using CodeFuelApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CodeFuelApi.Classes
{
    public class JwtToken
    {
        static byte[] Key = Encoding.UTF8.GetBytes("CODEFUEL_PRACTICE_SECRET_KEY_2026!!!!");

        public static string Generate(User user)
        {
            JwtSecurityTokenHandler TokenHandler = new JwtSecurityTokenHandler();
            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                    new Claim("UserId", user.Id.ToString()),
                    new Claim("Role", user.Role)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            SecurityToken Token = TokenHandler.CreateToken(tokenDescriptor);
            return TokenHandler.WriteToken(Token);
        }

        public static int? GetUserIdFromToken(string token)
        {
            try
            {
                JwtSecurityToken JwtToken = ReadToken(token);
                string UserId = JwtToken.Claims.First(x => x.Type == "UserId").Value;
                return int.Parse(UserId);
            }
            catch
            {
                return null;
            }
        }

        public static string? GetRoleFromToken(string token)
        {
            try
            {
                JwtSecurityToken JwtToken = ReadToken(token);
                return JwtToken.Claims.First(x => x.Type == "Role").Value;
            }
            catch
            {
                return null;
            }
        }

        private static JwtSecurityToken ReadToken(string token)
        {
            JwtSecurityTokenHandler TokenHandler = new JwtSecurityTokenHandler();
            TokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken ValidatedToken);

            return (JwtSecurityToken)ValidatedToken;
        }
    }
}
