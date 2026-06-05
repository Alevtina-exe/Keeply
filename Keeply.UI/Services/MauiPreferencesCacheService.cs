using Keeply.Core.Interfaces.Services;
using Keeply.Core.Entities;

namespace Keeply.UI.Services
{
    public class MauiPreferencesCacheService : ILocalCacheService
    {
        private const string IdKey = "current_user_id";
        private const string EmailKey = "current_user_email";
        private const string UsernameKey = "current_user_username";
        private const string AvatarKey = "current_user_avatar";

        public User? GetCurrentUser()
        {
            string id = Preferences.Get(IdKey, string.Empty);
            if (string.IsNullOrEmpty(id))
                return null;

            return new User
            {
                Id = id,
                Email = Preferences.Get(EmailKey, "Без email"),
                Username = Preferences.Get(UsernameKey, "Пользователь"),
                AvatarUrl = Preferences.Get(AvatarKey, "default_avatar.png")
            };
        }

        public bool IsUserLoggedIn()
        {
            string id = Preferences.Get(IdKey, string.Empty);
            return !string.IsNullOrEmpty(id);
        }

        public void SaveCurrentUser(User user)
        {
            Preferences.Set(IdKey, user.Id);
            Preferences.Set(EmailKey, user.Email);
            Preferences.Set(UsernameKey, user.Username);
            Preferences.Set(AvatarKey, user.AvatarUrl);
        }

        public void Clear()
        {
            Preferences.Remove(IdKey);
            Preferences.Remove(EmailKey);
            Preferences.Remove(UsernameKey);
            Preferences.Remove(AvatarKey);
        }
    }
}
