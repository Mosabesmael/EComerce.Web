using Application.DTOs.User;
using Application.Interfasces;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EC_Web.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterUserDto registerUserDto)
        {
            try
            {
                var user = await _userService.RegisterAsync(registerUserDto);
                return StatusCode(201, user);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }


        [HttpPost("Login")]

        public async Task<ActionResult<AuthResponseDto>> Login(LoginUserDto loginUserDto)
        {
            try
            {
                var user = await _userService.LoginAsync(loginUserDto);
                if (user is null)
                {
                    return Unauthorized("Invalid email or password.");
                }
                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
