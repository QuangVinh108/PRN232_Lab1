using System.Threading.Tasks;
using PRN232.Lab1.IdentityService.Entities;

namespace PRN232.Lab1.IdentityService.IRepository
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByRefreshTokenAsync(string refreshToken);
        Task UpdateUserAsync(User user);
    }
}
