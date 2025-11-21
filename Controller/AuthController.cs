using BookmasterServer.Controller.Request;
using BookmasterServer.Controller.Response;
using BookmasterServer.Service;
using Microsoft.AspNetCore.Mvc;

namespace BookmasterServer.Controller
{

    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Авторизация библиотекаря
        // POST api/auth
        [HttpPost]
        public ActionResult<AuthResponse> Login(
            [FromBody] AuthRequest authRequest)
        {
            if (string.IsNullOrWhiteSpace(authRequest.username))
                ModelState.AddModelError("username", "Требуется ввести логин");

            if (string.IsNullOrWhiteSpace(authRequest.password))
                ModelState.AddModelError("password", "Требуется ввести пароль");

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Некорректные учётные данные");
                return BadRequest(ModelState);
            }

            var authResult = _authService.Login(authRequest);

            if (authResult == null)
                return Unauthorized("Неверные учётные данные");

            return authResult; // Результат авторизации
        }
    }
}