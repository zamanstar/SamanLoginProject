using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamanLoginProject.Server.Contracts
{
    public interface IAuthService
    {
         AuthResult Authenticate(LoginDto login);
    }
}
