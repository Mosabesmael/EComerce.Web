using Application.DTOs.User;
using Application.Interfasces;
using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly ITokenService _tokenService;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher , ITokenService tokenService)
        {
            _tokenService = tokenService;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        private UserDto ToDto (User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                EMail = user.Email,
                Role = user.Role
            };
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto registerUserDto)
        {
            if (string.IsNullOrWhiteSpace(registerUserDto.Name))
            {
                throw new ArgumentException("Name cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(registerUserDto.Email))
            {
                throw new ArgumentException("Email cannot be empty.");
            }
            var email = registerUserDto.Email.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(registerUserDto.Password))
            {
                throw new ArgumentException("Password cannot be empty.");
            }
            var existingUser = await _userRepository.GetUserByEmailAsync(email);
            if (existingUser is not null)
            {
                throw new InvalidOperationException("This email is already registred ");
            }
            var user = new User
            {
                Name = registerUserDto.Name,
                Email = email
            };
            user.PasswordHash = _passwordHasher.Hash(user, registerUserDto.Password);

            await _userRepository.AddAsync(user);
            return new AuthResponseDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                
                Token = _tokenService.GenerateToken(ToDto(user))
            };

        }


        public async Task<AuthResponseDto?> LoginAsync (LoginUserDto loginUserDto)
        {
            if (string.IsNullOrWhiteSpace(loginUserDto.Email))
            {
                throw new ArgumentException("Email cannot be empty.");
            }
            var email = loginUserDto.Email.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(loginUserDto.Password))
            {
                throw new ArgumentException("Password cannot be empty.");
            }

            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user is null) return null;

            var result = _passwordHasher.Verify(user, loginUserDto.Password);
            
            if (result == PasswordCheckResult.Failed)
            {
                return null;
            }
            if (result == PasswordCheckResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.Hash(user, loginUserDto.Password);
                await _userRepository.UpdateAsync(user);
                
            }
            return new AuthResponseDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Token = _tokenService.GenerateToken(ToDto(user))
            };

        }


        public async Task<AuthResponseDto?> GetByIdAsync (int id)
        {
            var user = await _userRepository.GetUserAsync(id);
            if (user is null)
            {
                return null;
            }
            return new AuthResponseDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Token = string.Empty
            };

        }


    }
}
