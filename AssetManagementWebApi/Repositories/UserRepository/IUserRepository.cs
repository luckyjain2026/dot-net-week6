using AssetManagementWebApi.Models;

namespace AssetManagementWebApi.Repositories.UserRepository
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);

        Task<IEnumerable<User>> GetAllAsync();

        Task AddAsync(User user);
        Task<User?> GetByEmailAsync(string email);

    }
}