using Hospital.Application.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Hospital.Application.Services.Contracts
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
        Task<SignInResult> LoginAsync(LoginDto dto);
        Task LogoutAsync();
    }
}
