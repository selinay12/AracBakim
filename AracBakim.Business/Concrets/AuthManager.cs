using AracBakim.Business.Interfaces;
using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AracBakim.Business.Concrets
{
    public class AuthManager : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthManager(UserManager<AppUser> userManager, IConfiguration configuration, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _configuration = configuration;
            _signInManager = signInManager;
        }

        public AuthManager(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IConfiguration configuration)
        {
            _userManager=userManager;
            _signInManager=signInManager;
            _configuration=configuration;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(loginDto.Email);
                if (user == null)
                {
                    return new AuthResponseDto
                    {
                        IsSuccess = false,
                        Message = "Kullanıcı bulunamadı",
                        Errors = new List<string> { "Email veya şifre hatalı" }
                    };
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
                if (!result.Succeeded)
                {
                    return new AuthResponseDto
                    {
                        IsSuccess = false,
                        Message = "Giriş başarısız",
                        Errors = new List<string> { "Email veya şifre hatalı" }
                    };
                }

                // Update last login date
                user.LastLoginDate = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                var token = GenerateJwtToken(user);
                var refreshToken = GenerateRefreshToken();

                return new AuthResponseDto
                {
                    IsSuccess = true,
                    Message = "Giriş başarılı",
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddHours(1),
                    User = new UserInfoDto
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        FullName = user.FullName,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        CreatedDate = user.CreatedDate,
                        LastLoginDate = user.LastLoginDate
                    }
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Giriş sırasında hata oluştu",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            try
            {
                var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
                if (existingUser != null)
                {
                    return new AuthResponseDto
                    {
                        IsSuccess = false,
                        Message = "Kayıt başarısız",
                        Errors = new List<string> { "Bu email adresi zaten kullanılıyor" }
                    };
                }

                var user = new AppUser
                {
                    UserName = registerDto.Email,
                    Email = registerDto.Email,
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    PhoneNumber = registerDto.PhoneNumber,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    CreatedDate = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, registerDto.Password);
                if (!result.Succeeded)
                {
                    return new AuthResponseDto
                    {
                        IsSuccess = false,
                        Message = "Kayıt başarısız",
                        Errors = result.Errors.Select(e => e.Description).ToList()
                    };
                }

                var token = GenerateJwtToken(user);

                return new AuthResponseDto
                {
                    IsSuccess = true,
                    Message = "Kayıt başarılı",
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddHours(1),
                    User = new UserInfoDto
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        FullName = user.FullName,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        CreatedDate = user.CreatedDate,
                        LastLoginDate = user.LastLoginDate
                    }
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Kayıt sırasında hata oluştu",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AuthResponseDto> LogoutAsync()
        {
            try
            {
                await _signInManager.SignOutAsync();
                
                return new AuthResponseDto
                {
                    IsSuccess = true,
                    Message = "Çıkış başarılı"
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Çıkış sırasında hata oluştu",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                // In a real application, you would validate the refresh token
                // and generate a new JWT token. For now, we'll return an error.
                return Task.FromResult(new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Token yenileme henüz implement edilmedi",
                    Errors = new List<string> { "Bu özellik geliştirme aşamasında" }
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Token yenileme sırasında hata oluştu",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        private string GenerateJwtToken(AppUser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "DefaultSecretKey12345678901234567890");
            
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim("FirstName", user.FirstName),
                new Claim("LastName", user.LastName),
                new Claim("PhoneNumber", user.PhoneNumber ?? "")
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _configuration["Jwt:Issuer"] ?? "AracBakim",
                Audience = _configuration["Jwt:Audience"] ?? "AracBakimUsers",
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), 
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
