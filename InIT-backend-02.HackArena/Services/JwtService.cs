using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace InIT_backend_02.HackArena.Services
{
    public class JwtService
    {
		private readonly string secretKey;
		public string? UserId { get; set; } = null;
        public string? Email { get; set; } = null;
        public JwtService ()
        {
            this.secretKey = GetConnectionString();
		}

        private string GetConnectionString()
        {
            string jwtSecretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY");
            if (jwtSecretKey.IsNullOrEmpty())
            {
                throw new Exception("JWT_SECRET_KEY is not set.");
            }
            return jwtSecretKey;
        }

        public bool ValidateToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(this.secretKey);

                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };

                var principal = tokenHandler.ValidateToken(token, parameters, out var validatedToken);

                UserId = principal.FindFirst("id")?.Value;
                Email = principal.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value;

                return true;
            }
            catch (Exception)
            {
                throw new Exception("User not authorized.");
            }
        }
    }
}
