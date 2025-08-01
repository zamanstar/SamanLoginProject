
using SamanLoginProject.Server.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SamanLoginProject.Server.Contracts;

namespace SamanLoginProject.Server.Infrastructure.Domain.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly SamanLoginProjectDbContext _context;

        public UserRepository(SamanLoginProjectDbContext context)
        {
            _context = context;
        }

        public User? GetByUsername(string username)
        {
            return _context.Users.SingleOrDefault(u => u.Username == username);
        }

        public async Task<EntityEntry<User>> AddAsync(User User)
        {     

            return await _context.Users.AddAsync(User);
            
        }

        public EntityEntry<User> Add(User User)
        {
           var user = _context.Users.Add(User);
            _context.SaveChanges();
            return user;
        }

        public async Task Delete(User User)
        {
            _context.Users.Remove(User);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
            
        }

        public async Task<User> GetAsync(int UserId)
        {
            return await _context.Users.FindAsync(UserId);
        }

        public void Update(User User)
        {         
            _context.Users.Update(User);
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
