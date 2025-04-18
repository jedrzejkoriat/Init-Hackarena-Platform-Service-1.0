using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace InIT_backend_02.HackArena.Services
{
    public class JwtTokenValidationService
    {
        public string? UserId { get; set; } = null;
        public string? Email { get; set; } = null;
        public bool ValidateToken(string token)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // zapewnia, że znajdziesz plik w aktualnym katalogu
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true) // dla dev/produkcji
                .Build();

            string secretKey = configuration.GetSection("JwtConfig")["SecretKey"];

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(secretKey);

                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };

                var principal = tokenHandler.ValidateToken(token, parameters, out var validatedToken);

                UserId = principal.FindFirst("userId")?.Value;
                Email = principal.FindFirst("email")?.Value;

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
