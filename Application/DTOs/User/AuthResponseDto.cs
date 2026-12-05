using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.User
{
    public class AuthResponseDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;


    }
}
