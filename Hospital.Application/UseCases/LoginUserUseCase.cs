using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using Microsoft.AspNetCore.Identity;

public class LoginUserUseCase
{
    private readonly IAuthService _authService;

    public LoginUserUseCase(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<SignInResult> Execute(LoginDto dto)
    {
        return await _authService.LoginAsync(dto);
    }
}
