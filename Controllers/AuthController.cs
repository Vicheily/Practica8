using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Practica8.Data;
using Practica8.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Practica8.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context,
                              IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            string passwordHash = HashPassword(request.Password);
           

            Console.WriteLine("HASH GENERADO:");
            Console.WriteLine(passwordHash);

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u =>
                u.Username == request.Username &&
                u.PasswordHash == passwordHash);

            if (usuario == null)
            {
                return Unauthorized("Credenciales incorrectas.");
            }

            var token = GenerateJwtToken(usuario);

            return Ok(new
            {
                token
            });
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();

            var bytes = sha256.ComputeHash(
                Encoding.UTF8.GetBytes(password));

            return Convert.ToHexString(bytes);
        }

        private string GenerateJwtToken(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario.Username),
                new Claim("Id", usuario.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
        [HttpPost("refresh")]
        public IActionResult RefreshToken(RefreshRequest request)
        {
            var handler = new JwtSecurityTokenHandler();

            try
            {
                var jwtToken = handler.ReadJwtToken(request.Token);

                var username = jwtToken.Claims
                    .FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

                var id = jwtToken.Claims
                    .FirstOrDefault(c => c.Type == "Id")?.Value;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(id))
                {
                    return BadRequest("Token invalido.");
                }

                var claims = new[]
                {
            new Claim(ClaimTypes.Name, username),
            new Claim("Id", id)
        };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _configuration["Jwt:Key"]!));

                var creds = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

                var newToken = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(60),
                    signingCredentials: creds);

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler()
                        .WriteToken(newToken)
                });
            }
            catch
            {
                return BadRequest("Token invalido.");
            }
        }
    }

}
