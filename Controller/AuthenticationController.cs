using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Service;
using Microsoft.AspNetCore.Authorization;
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
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            if (string.IsNullOrWhiteSpace(loginRequestDto.username))
                ModelState.AddModelError("username", "Требуется ввести логин");

            if (string.IsNullOrWhiteSpace(loginRequestDto.password))
                ModelState.AddModelError("password", "Требуется ввести пароль");

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Некорректные учётные данные");
                return BadRequest(ModelState);
            }

            var authResult = await _authenticationService.Login(loginRequestDto);

            if (authResult == null)
                return Unauthorized("Неверные учётные данные");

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