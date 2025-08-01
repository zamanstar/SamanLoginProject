using SamanLoginProject.Server.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SamanLoginProject.Server.Domain.Users;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using SamanLoginProject.Server.Tools;

namespace SamanLoginProject.Server.Application
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IHashService _hashService;
        private readonly string _secretKey;

        public AuthService(IUserRepository userRepository,
                            IConfiguration configuration,
                            ITokenService tokenService,
                            IHashService hashService )
        {
            _userRepository = userRepository;
            _secretKey = configuration["Jwt:SecretKey"];
            _tokenService = tokenService;
            _hashService = hashService;
        }

        public AuthResult Authenticate(LoginDto login)
        {
            var user = _userRepository.GetByUsername(login.Username);
            if (user == null || !_hashService.VerifyPassword(login.Password, user.PasswordHash, user.PasswordSalt))
                return new AuthResult { IsSuccessful = false };

            var token = _tokenService.GenerateToken(user.Username, _secretKey);
            return new AuthResult { IsSuccessful = true, Token = token };
        }
    }
}
