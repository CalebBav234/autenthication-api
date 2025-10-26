using Autenthication.Models.Dtos;
using Autenthication.Models.Responses;

namespace Autenthication.Services
{
    public interface IAuthService
    {
        Task<UserResponse> RegisterAsync(RegisterDto registerDto);

        Task<bool> VerifyCredentials(LoginDto loginDto);

        Task<(bool ok, string? token)> LoginAsync(LoginDto loginDto);


    }
}