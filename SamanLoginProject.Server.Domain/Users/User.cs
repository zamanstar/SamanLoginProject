using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SamanLoginProject.Server.Domain.Enums;

namespace SamanLoginProject.Server.Domain.Users
{
    public class User
    {      
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public byte[] PasswordSalt { get; set; }
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";

    }
}
