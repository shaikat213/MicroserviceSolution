using IdentityService.Application.Interfaces;
using IdentityService.Domain;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IdentityDbContext _context;

        public IUserRepository Users { get; }

        public UnitOfWork(IdentityDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
