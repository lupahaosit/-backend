using BookmasterServer.Controllers.Request;
using Microsoft.AspNetCore.Authorization;
using BookmasterServer.Controllers.DTO;
using BookmasterServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookmasterServer.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private const string COOKIES_KEY_AUTH_TOKEN = nameof(COOKIES_KEY_AUTH_TOKEN);
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        
        [HttpPost("login")]
        public async Task<ActionResult<LoginDto>> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            if (string.IsNullOrWhiteSpace(loginRequestDto.username) || string.IsNullOrWhiteSpace(loginRequestDto.password))
                return BadRequest("Некорректные учётные данные");

            var authResult = await _authenticationService.Login(loginRequestDto);
            
            Response.Cookies.Append(COOKIES_KEY_AUTH_TOKEN, authResult.token);
            
            return authResult;
        }

        [HttpGet("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            Response.Cookies.Delete(COOKIES_KEY_AUTH_TOKEN);
            return Ok();
        }
    }
}