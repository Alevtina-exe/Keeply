namespace Keeply.Core.Interfaces.Services;

public interface ISecureStorageService
{
    Task SaveAsync(string key, string value);
    Task<string?> GetAsync(string key);
    void Remove(string key);
}