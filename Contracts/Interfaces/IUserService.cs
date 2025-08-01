using SamanLoginProject.Server.Contracts.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamanLoginProject.Server.Contracts.Interfaces
{
    public interface IUserService
    {
        ProfileDto GetUserProfileByUserName(string userName);
        Task<bool> InsertUser(RegisterDto dto);
    }
}
