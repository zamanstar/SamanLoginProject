using SamanLoginProject.Server.Contracts;
using SamanLoginProject.Server.Contracts.Dtos;
using SamanLoginProject.Server.Contracts.Interfaces;
using SamanLoginProject.Server.Domain.Users;
using SamanLoginProject.Server.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace SamanLoginProject.Server.Application
{
    public class UserService : IUserService
    {
        readonly private IUserRepository _userRepository;
        readonly private IHashService _hashService;
        public UserService(IUserRepository userRepository, IHashService hashService)
        {
            _userRepository = userRepository;
            _hashService = hashService;
        }

        public ProfileDto GetUserProfileByUserName(string userName)
        {
            var user = _userRepository.GetByUsername(userName);
            if (user == null)
                throw new ValidationException("این کاربر در سیستم موجود نمی باشد");

            return new ProfileDto
            {
                Address = user.Address,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Username
            };

        }
        public async Task<bool> InsertUser(RegisterDto dto)
        {
            try
            {
                byte[] passwordSalt;
                var passwordHash = _hashService.HashPassword(dto.Password, out passwordSalt);

                var user = new User()
                {
                    Username = dto.Username,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    Email = dto.Email,
                    Address = dto.Address
                };
                var result = await _userRepository.AddAsync(user);
                await _userRepository.CommitAsync();

                return (result != null);
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.Message.Contains("duplicate"))
                    throw new ValidationException("کلمه کاربری تکراری می باشد");
                else
                    throw new Exception(ex.Message);
            }
        }

    }
}
