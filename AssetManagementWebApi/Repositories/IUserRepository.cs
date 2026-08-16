using AssetManagementWebApi.Models;

namespace AssetManagementWebApi.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);

        Task<IEnumerable<User>> GetAllAsync();

        Task AddAsync(User user);
    }
}