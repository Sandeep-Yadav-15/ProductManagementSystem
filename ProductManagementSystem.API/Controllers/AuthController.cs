using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Interfaces;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Infrastructure.Data;

namespace ProductManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ApplicationDbContext _context;

        public AuthController(IJwtTokenGenerator jwtTokenGenerator,
               ApplicationDbContext context)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string username)
        {
            var accessToken =
                _jwtTokenGenerator.GenerateToken(username);

            var refreshToken =
                _jwtTokenGenerator.GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                Username = username,
                Expires = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            _context.RefreshTokens.Add(refreshTokenEntity);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(
            RefreshTokenRequestDto request)
        {
            var storedToken = await _context.RefreshTokens.FirstOrDefaultAsync(x =>
            x.Token == request.RefreshToken &&!x.IsRevoked);
            if (storedToken == null)
            {
                return Unauthorized("Invalid refresh token.");
            }

            var newAccessToken = _jwtTokenGenerator.GenerateToken(storedToken.Username);
            return Ok(new
            {
                AccessToken = newAccessToken
            });
        }
    }
}
