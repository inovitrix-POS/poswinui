using System.Threading.Tasks;
using POS_System.Data.Entities;

namespace POS_System.Services;

public interface IAuthenticationService
{
    Task<User?> AuthenticateAsync(string username, string password);
    Task<User?> GetCurrentUserAsync();
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task LogoutAsync();
    bool IsAuthenticated { get; }
    User? CurrentUser { get; }
    Task<bool> HasPermissionAsync(string permission);
}