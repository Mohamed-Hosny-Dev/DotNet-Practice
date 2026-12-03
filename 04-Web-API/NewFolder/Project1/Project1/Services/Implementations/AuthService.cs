using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using Project1.Data;
using Project1.DTOs;
using Project1.Models;
using Project1.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Project1.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITIContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            ITIContext context,
            IConfiguration configuration,
            IMemoryCache cache)
        {
            _userManager = userManager;
            _context = context;
            _configuration = configuration;
            _cache = cache;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser is not null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Email is already registered."
                };
            }

            var user = new ApplicationUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = errors
                };
            }

            return await GenerateAuthTokensAsync(user, "Registration successful.");
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid email or password."
                };
            }

            return await GenerateAuthTokensAsync(user, "Login successful.");
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, string? accessToken = null)
        {
            var storedToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (storedToken is null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid refresh token."
                };
            }

            // لو التوكن اتعمله Revoke قبل كده وحد بيحاول يستخدمه تاني -> نلغي كل جلسات اليوزر للأمان
            if (storedToken.IsRevoked)
            {
                await RevokeAllUserTokensAsync(storedToken.UserId);
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Refresh token has already been revoked."
                };
            }

            if (storedToken.IsExpired)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Refresh token has expired."
                };
            }

            // 1. عمل Revoke للـ Refresh Token القديم
            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;

            // 2. عمل Blacklist للـ Access Token القديم (سواء من الداتابيز أو من الـ Header)
            BlacklistByJti(storedToken.AccessTokenJti, storedToken.AccessTokenExpiresAt);
            BlacklistAccessToken(accessToken);

            // 3. إصدار التوكنز الجديدة وربطها بالقديم
            var response = await GenerateAuthTokensAsync(storedToken.User, "Token refreshed successfully.", saveChanges: false);
            storedToken.ReplacedByToken = response.RefreshToken;

            await _context.SaveChangesAsync();
            return response;
        }

        public async Task<bool> RevokeTokenAsync(string refreshToken, string? accessToken = null)
        {
            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (storedToken is null || !storedToken.IsActive)
                return false;

            // 1. إلغاء الـ Refresh Token
            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;

            // 2. تعطيل الـ Access Token المرتبط بيه فوراً
            BlacklistByJti(storedToken.AccessTokenJti, storedToken.AccessTokenExpiresAt);
            BlacklistAccessToken(accessToken);

            await _context.SaveChangesAsync();
            return true;
        }

        private async Task RevokeAllUserTokensAsync(string userId)
        {
            var activeTokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            foreach (var token in activeTokens)
            {
                token.IsRevoked = true;
                token.RevokedAt = DateTime.UtcNow;
                BlacklistByJti(token.AccessTokenJti, token.AccessTokenExpiresAt);
            }

            await _context.SaveChangesAsync();
        }

        private void BlacklistByJti(string? jti, DateTime? expiresAtUtc)
        {
            if (string.IsNullOrEmpty(jti) || expiresAtUtc is null)
                return;

            var expiration = new DateTimeOffset(DateTime.SpecifyKind(expiresAtUtc.Value, DateTimeKind.Utc));
            if (expiration > DateTimeOffset.UtcNow)
            {
                _cache.Set($"blacklist_{jti}", true, expiration);
            }
        }

        private void BlacklistAccessToken(string? accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
                return;

            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(accessToken))
                return;

            var jwt = handler.ReadJwtToken(accessToken);
            var jti = jwt.Id; // بيرجع قيمة الـ jti مباشرة
            BlacklistByJti(jti, jwt.ValidTo);
        }

        private async Task<AuthResponseDto> GenerateAuthTokensAsync(
            ApplicationUser user,
            string message,
            bool saveChanges = true)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"]!;
            var accessDuration = double.Parse(jwtSettings["DurationInMinutes"]!);
            var refreshDurationDays = double.Parse(jwtSettings["RefreshTokenDurationInDays"]!);

            var jti = Guid.NewGuid().ToString();
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(JwtRegisteredClaimNames.Jti, jti)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var accessTokenExpiration = DateTime.UtcNow.AddMinutes(accessDuration);

            var jwtToken = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: accessTokenExpiration,
                signingCredentials: credentials
            );

            var refreshTokenEntity = new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                ExpiresAt = DateTime.UtcNow.AddDays(refreshDurationDays),
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id,
                AccessTokenJti = jti,
                AccessTokenExpiresAt = accessTokenExpiration
            };

            await _context.RefreshTokens.AddAsync(refreshTokenEntity);

            if (saveChanges)
            {
                await _context.SaveChangesAsync();
            }

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = message,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                ExpiresAt = accessTokenExpiration,
                RefreshToken = refreshTokenEntity.Token,
                RefreshTokenExpiresAt = refreshTokenEntity.ExpiresAt,
                Email = user.Email,
                FullName = user.FullName
            };
        }
    }
}