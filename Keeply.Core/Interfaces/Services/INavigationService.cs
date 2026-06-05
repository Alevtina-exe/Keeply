namespace Keeply.Core.Interfaces.Services
{
    public interface INavigationService
    {
        Task GoToPageAsync(string page, IDictionary<string, object>? parameters = null);
        Task<string?> GetPhotoPathAsync();
        
    }
}
