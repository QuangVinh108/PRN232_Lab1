using PRN232.Lab1.Services.BusinessModels;
using System.Threading.Tasks;

namespace PRN232.Lab1.Services.IService
{
    public interface IAuthService
    {
        Task<AuthResult?> LoginAsync(string username, string password);
        Task<AuthResult?> RefreshTokenAsync(string refreshToken);
    }
}
