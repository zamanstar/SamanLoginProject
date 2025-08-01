using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamanLoginProject.Server.Contracts
{
    public class AuthResult
    {
        public bool IsSuccessful { get; set; }
        public string Token { get; set; }
    }
}
