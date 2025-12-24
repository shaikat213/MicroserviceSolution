using IdentityService.Application.Interfaces;
using IdentityService.Domain;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure
{
    public class UserRepository:IUserRepository
    {
        private readonly IdentityDbContext _context;

        public UserRepository(IdentityDbContext context) 
        {  
            _context = context; 
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
    }
}
