using PRN232.Lab1.IdentityService.BusinessModels;
using System.Threading.Tasks;

namespace PRN232.Lab1.IdentityService.Services
{
    public interface IAuthService
    {
        Task<AuthResult?> LoginAsync(string username, string password);
        Task<AuthResult?> RefreshTokenAsync(string refreshToken);
    }
}
