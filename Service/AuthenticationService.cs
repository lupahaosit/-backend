using BookmasterServer.Controllers.Request;
using BookmasterServer.Models.Interfaces;
using BookmasterServer.Controllers.DTO;
using BookmasterServer.DTO.Response;

namespace BookmasterServer.Services
{
    public class AuthenticationService : IDisposable, IAuthenticationService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenProvider _tokenProvider;
        private readonly ICredentialRepository _credentialRepository;
        public AuthenticationService(IPasswordHasher passwordHasher, ITokenProvider tokenProvider, ICredentialRepository credentialRepository)
        {
            _passwordHasher = passwordHasher;
            _tokenProvider = tokenProvider;
            _credentialRepository = credentialRepository;
        }

        public void Dispose() { }

        public async Task<LoginDto?> Login(LoginRequestDto loginRequestDto)
        {
            var passwordHash = _passwordHasher.HashPassword(loginRequestDto.password);
            var isValidAccount = await _credentialRepository.IsValidAccount(loginRequestDto.username, passwordHash);
            
            if (isValidAccount)
            {
                var token =  _tokenProvider.GenerateToken(loginRequestDto);
                return new LoginDto(token, loginRequestDto.username);
            }
            
            return null;
        }
    }
}