using Supabase.Gotrue;
using Supabase.Gotrue.Interfaces;
using Newtonsoft.Json;
using System.Diagnostics;

namespace Keeply.Data.Services;

public class SupabaseSessionHandler : IGotrueSessionPersistence<Session>
{
    private readonly ISecureStorageService _storage;
    private const string SessionKey = "supabase_session";

    public SupabaseSessionHandler(ISecureStorageService storage) => _storage = storage;

    public void DestroySession() => _storage.Remove(SessionKey);

    public void SaveSession(Session session)
    {
        if (session == null) return;

        var json = JsonConvert.SerializeObject(session);

        Task.Run(async () => await _storage.SaveAsync(SessionKey, json)).GetAwaiter().GetResult();

        Debug.WriteLine($"[Auth] Session saved. CreatedAt: {session.CreatedAt}");
    }

    public Session? LoadSession()
    {
        var json = Task.Run(async () => await _storage.GetAsync(SessionKey)).GetAwaiter().GetResult();

        if (string.IsNullOrEmpty(json)) return null;

        try
        {
            var session = JsonConvert.DeserializeObject<Session>(json);

            if (session != null)
            {
                Debug.WriteLine($"[Auth] Session loaded. Expired: {session.Expired()}");
            }
            return session;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Auth Error] Failed to load session: {ex.Message}");
            return null;
        }
    }
}