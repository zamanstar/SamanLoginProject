using Microsoft.EntityFrameworkCore.ChangeTracking;
using SamanLoginProject.Server.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamanLoginProject.Server.Contracts
{
    public interface IUserRepository
    {
        User? GetByUsername(string username);
        Task<EntityEntry<User>> AddAsync(User coupon);
        EntityEntry<User> Add(User User);
        void Update(User coupon);
        
        Task<User> GetAsync(int couponId);
        Task<IEnumerable<User>> GetAllAsync();
        Task CommitAsync();
        Task Delete(User coupon);
    }
}
