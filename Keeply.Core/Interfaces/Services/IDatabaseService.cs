namespace Keeply.Core.Interfaces.Services;

public interface IDatabaseService
{
    Task InitializeAsync();

    Task<List<T>> GetAllAsync<T>() where T : new();

    Task<T> GetByIdAsync<T>(object id) where T : new();

    Task<int> SaveAsync<T>(T item) where T : new();

    Task<int> DeleteAsync<T>(T item) where T : new();
}