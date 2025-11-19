using BookmasterServer.Controllers.DTO;
using BookmasterServer.Controllers.Request;
using BookmasterServer.Models;
using BookmasterServer.Services;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookmasterServer.Controllers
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
            if (authRequest == null || authRequest.username == null || authRequest.password == null)
                return BadRequest("Некорректные учётные данные");

            var authResult = _authService.Login(authRequest);

            if (authResult == null)
                return Unauthorized("Неверные учётные данные");

            return authResult; // Результат авторизации
        }
    }
}