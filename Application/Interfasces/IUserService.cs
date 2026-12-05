using Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfasces
{
    public interface IUserService
    {
        Task<AuthResponseDto?> GetByIdAsync(int userId);
        Task<AuthResponseDto> RegisterAsync(RegisterUserDto registerUserDto);

        Task<AuthResponseDto?> LoginAsync(LoginUserDto loginUserDto);


    }
}
