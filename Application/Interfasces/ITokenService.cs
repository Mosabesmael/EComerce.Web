using Application.DTOs.User;

namespace Application.Interfasces
{
    public interface ITokenService
    {
        string GenerateToken(UserDto userDto);
    }
}
