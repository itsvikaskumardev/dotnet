
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService
{
    public class AuthEndpoints
    {
        public static void MapAuthEndpoints(IEndpointRouteBuilder app)
        {
            // POST: /api/login
            app.MapPost("/api/login", (LoginRequest request) =>
            {
                // Demo credentials (no database)
                if (request.Username != "admin" || request.Password != "12345")
                {
                    return Results.Unauthorized();
                }

                var token = GenerateToken(request.Username);

                return Results.Ok(new
                {
                    AccessToken = token,
                    TokenType = "Bearer"
                });
            });
        }

        // Private method to generate JWT token
        private static string GenerateToken(string username)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("this-is-a-demo-secret-key-123456789")
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: "AuthService",
                audience: "ApiGateway",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    // Login request model
    public record LoginRequest(string Username, string Password);
}
