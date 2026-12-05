using Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfasces
{
    public interface IUserService
    {

        Task<UserDto> RegisterAsync(RegisterUserDto registerUserDto);

        Task<UserDto?> LoginAsync(LoginUserDto loginUserDto);


    }
}
