using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<bool> ExistsAsync(string email);
    Task<string> AddAsync(User user);
    Task<User?> SignInAsync(string email, string password);
    Task<string> UploadAvatarAsync(string userId, string localFilePath);
    User? GetCurrentUser();
    Task SignOutAsync();
    void RecoverSession();

}