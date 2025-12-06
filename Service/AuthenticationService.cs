using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Persistence;
using BookmasterServer.Repository;

namespace BookmasterServer.Service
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

        public async Task<LoginResponse?> Login(LoginRequestDto loginRequestDto)
        {
            var passwordHash = _passwordHasher.HashPassword(loginRequestDto.password);
            var isValidAccount = await _credentialRepository.IsValidAccount(loginRequestDto.username, passwordHash);

            if (isValidAccount)
            {
                var token = _tokenProvider.GenerateToken(loginRequestDto);
                return new LoginResponse(token, loginRequestDto.username);
            }

            return null;
        }
    }
}