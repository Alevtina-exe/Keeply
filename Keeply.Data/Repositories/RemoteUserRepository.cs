using Keeply.Core.Entities;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;
using System.IO;
using Supabase;

namespace Keeply.Data.Repositories;

public class RemoteUserRepository : IUserRepository
{
    private readonly Client _supabase;
    private readonly ILocalCacheService _localCache;

    public RemoteUserRepository(Client supabase, ILocalCacheService localCache)
    {
        _supabase = supabase;
        _localCache = localCache;
    }

    public async Task<bool> ExistsAsync(string email)
    {
        return false;
    }

    public async Task<string> AddAsync(User user)
    {
        var options = new Supabase.Gotrue.SignUpOptions
        {
            Data = new Dictionary<string, object>
            {
                { "username", user.Username },
                { "avatar_url", user.AvatarUrl ?? "default_avatar.png" },
                { "email", user.Email },
                { "created_at", DateTime.UtcNow }
            }
        };

        var session = await _supabase.Auth.SignUp(user.Email, user.Password, options);

        if (session?.User == null)
            throw new Exception("Ошибка регистрации.");

        user.Id = session.User.Id;
        if (string.IsNullOrEmpty(user.AvatarUrl))
        {
            user.AvatarUrl = "default_avatar.png";
        }
        _localCache.SaveCurrentUser(user);

        return session.User.Id;
    }

    public async Task<User?> SignInAsync(string email, string password)
    {
        try
        {
            var session = await _supabase.Auth.SignIn(email, password);

            if (session != null && !string.IsNullOrEmpty(session.AccessToken) && session.User != null)
            {
                var user = new User
                {
                    Id = session.User.Id,
                    Email = session.User.Email,
                    Username = session.User.UserMetadata != null && session.User.UserMetadata.ContainsKey("username")
                        ? session.User.UserMetadata["username"]?.ToString() ?? "Пользователь"
                        : "Пользователь",
                    AvatarUrl = session.User.UserMetadata != null && session.User.UserMetadata.ContainsKey("avatar_url")
                        ? session.User.UserMetadata["avatar_url"]?.ToString() ?? "default_avatar.png"
                        : "default_avatar.png"
                };

                _localCache.SaveCurrentUser(user);

                return user;
            }

            return null;
        }
        catch (Supabase.Gotrue.Exceptions.GotrueException ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка авторизации: {ex.Message}");
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task SignOutAsync()
    {
        try
        {
            await _supabase.Auth.SignOut();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при выходе: {ex.Message}");
        }
        finally
        {
            _localCache.Clear();
        }
    }

    public User? GetCurrentUser()
    {
        var cachedUser = _localCache.GetCurrentUser();
        if (cachedUser != null)
        {
            return cachedUser;
        }

        var supabaseUser = _supabase.Auth.CurrentUser;

        if (supabaseUser == null)
            return null;

        var user = new User
        {
            Id = supabaseUser.Id,
            Email = supabaseUser.Email,
            Username = supabaseUser.UserMetadata != null && supabaseUser.UserMetadata.ContainsKey("username")
                ? supabaseUser.UserMetadata["username"]?.ToString() ?? "Пользователь"
                : "Пользователь",
            AvatarUrl = supabaseUser.UserMetadata != null && supabaseUser.UserMetadata.ContainsKey("avatar_url")
                ? supabaseUser.UserMetadata["avatar_url"]?.ToString() ?? "default_avatar.png"
                : "default_avatar.png"
        };

        _localCache.SaveCurrentUser(user);

        return user;
    }

    public async Task<string> UploadAvatarAsync(string userId, string localFilePath)
    {
        try
        {
            string bucketName = "profile_pictures";
            string extension = Path.GetExtension(localFilePath);
            string supabaseStoragePath = $"{userId}/avatar{extension}";

            await _supabase.Storage
                .From(bucketName)
                .Upload(localFilePath, supabaseStoragePath, new Supabase.Storage.FileOptions { Upsert = true });

            string publicUrl = _supabase.Storage
                .From(bucketName)
                .GetPublicUrl(supabaseStoragePath);

            var attrs = new Supabase.Gotrue.UserAttributes
            {
                Data = new Dictionary<string, object>
                {
                    { "avatar_url", publicUrl }
                }
            };

            var updatedUser = await _supabase.Auth.Update(attrs);

            if (updatedUser != null)
            {
                var cachedUser = _localCache.GetCurrentUser();
                if (cachedUser != null)
                {
                    cachedUser.AvatarUrl = publicUrl;
                    _localCache.SaveCurrentUser(cachedUser);
                }
            }

            return publicUrl;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при загрузке аватара в Supabase: {ex.Message}");
            return string.Empty;
        }
    }
    public void RecoverSession()
    {
        _supabase.Auth.LoadSession();
    }
}