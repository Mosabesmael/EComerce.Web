using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.User
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string EMail { get; set; } = string.Empty;

        public UserRole Role { get; set; }

    }
}
