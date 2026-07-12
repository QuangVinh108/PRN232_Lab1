using PRN232.Lab1.Repositories.Entities;
using System.Threading.Tasks;

namespace PRN232.Lab1.Repositories.IRepository
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(int userId);
        Task<User?> GetByRefreshTokenAsync(string refreshToken);
        Task<User> CreateUserAsync(User user);
        Task UpdateUserAsync(User user);
    }
}
