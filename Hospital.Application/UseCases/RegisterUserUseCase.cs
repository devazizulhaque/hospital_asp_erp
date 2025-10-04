using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.UseCases
{
    public class RegisterUserUseCase(IAuthService authService)
    {
        private readonly IAuthService _authService = authService;

        public async Task<AuthResponseDto?> Execute(RegisterDto dto)
        {
            return await _authService.RegisterAsync(dto);
        }
    }
}
