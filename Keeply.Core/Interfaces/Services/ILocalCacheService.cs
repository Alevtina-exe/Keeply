using Keeply.Core.Entities;

namespace Keeply.Core.Interfaces.Services
{
    public interface ILocalCacheService
    {
        User? GetCurrentUser();
        void SaveCurrentUser(User user);
        bool IsUserLoggedIn();
        void Clear();
    }
}