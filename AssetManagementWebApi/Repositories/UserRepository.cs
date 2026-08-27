using AssetManagementWebApi.DataContext;
using AssetManagementWebApi.Interfaces;
using AssetManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementWebApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AssetDbContext _context;
        public UserRepository(AssetDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}