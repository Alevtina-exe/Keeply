using Keeply.Core.Interfaces.Services;

namespace Keeply.UI.Services;

public class MauiSecureStorageService : ISecureStorageService
{
    public async Task SaveAsync(string key, string value) =>
        await SecureStorage.Default.SetAsync(key, value);

    public async Task<string?> GetAsync(string key) =>
        await SecureStorage.Default.GetAsync(key);

    public void Remove(string key) =>
        SecureStorage.Default.Remove(key);
}
