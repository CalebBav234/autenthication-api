using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Autenthication.Models.Dtos;
using Autenthication.Models.Responses;
using Autenthication.Repositories;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
namespace Autenthication.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _config = config;
        }

        public async Task<UserResponse> RegisterAsync(RegisterDto registerDto)
        {
            var user = new User
            {
                Email = registerDto.Email,
                UserName = registerDto.Username,
                Role = registerDto.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password)
            };
            await _userRepository.AddUser(user);
            return new UserResponse
            {
                Id = user.id,
                Email = user.Email,
                Username = user.UserName,
                Role = user.Role
            };
        }
        public async Task<(bool ok, string? token)> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetUserByEmail(dto.Email);
            if (user == null)
            {
                return (false, null);
            }
            var ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!ok)
            {
                return (false, null);
            }
            var token = GenerateJwtToken(user);
            return (true, token);

        }

        public async Task<bool> VerifyCredentials(LoginDto dto)
        {
            var user = await _userRepository.GetUserByEmail(dto.Email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }
            var passwordIsEqual = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!passwordIsEqual)
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }
            return passwordIsEqual;
        }
        private string GenerateJwtToken(User user)
        {
            var jwtSection = _config.GetSection("Jwt");
            var key = jwtSection["Key"];
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];
            var expireMinutes = int.Parse(jwtSection["ExpireMinutes"]??"60");
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role)

            };
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var credentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}