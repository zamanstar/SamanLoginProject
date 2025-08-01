
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using SamanLoginProject.Server.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System.Net;
using SamanLoginProject.Server.Tools;
using SamanLoginProject.Server.Contracts;

namespace SamanLoginProject.Server.Infrastructure
{
    public class SamanLoginProjectDbContext : DbContext
    {
        private readonly IHashService _hashService;
        public SamanLoginProjectDbContext(DbContextOptions<SamanLoginProjectDbContext> options, IHashService hashService) : base(options)
        {
            _hashService = hashService;
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //این قسمت رو برای این که لوکال دیتا بیس رو در ابتدا به صورت دیتا دار داشته باشیم گذاشتم

            byte[] salt1,salt2,salt3;
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Username);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Address).HasMaxLength(255);
                entity.Property(u => u.FirstName).IsRequired().HasMaxLength(255);
                entity.Property(u => u.LastName).IsRequired().HasMaxLength(255);
            });

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Username = "admin",
                    PasswordHash = _hashService.HashPassword("admin123", out salt1),
                    PasswordSalt = salt1,
                    FirstName = "ali",
                    LastName = "ahmadi",
                    Email = "ahmadi@gmail.com",
                    Address = "vanak"
                },
                new User
                {
                    Username = "user1",
                    PasswordHash = _hashService.HashPassword("user123", out salt2),
                    PasswordSalt = salt2,
                    FirstName = "amin",
                    LastName = "zamani",
                    Email = "zamani@gmail.com",
                    Address = "enghelab"
                },
                new User
                {
                    Username = "user2",
                    PasswordHash = _hashService.HashPassword("user345", out salt3),
                    PasswordSalt = salt3,
                    FirstName = "sara",
                    LastName = "zandi",
                    Email = "zandi@gmail.com",
                    Address = "ferdos"
                }
            );
        }
    }

}

