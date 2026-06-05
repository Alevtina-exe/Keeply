using Keeply.Core.Interfaces.Services;

namespace Keeply.UI.Services
{
    public class MauiNavigationService : INavigationService
    {
        public async Task GoToPageAsync(string route, IDictionary<string, object>? parameters = null)
        {
            if (parameters != null)
                await Shell.Current.GoToAsync(route, parameters);
            else
                await Shell.Current.GoToAsync(route);

            var currentPage = Shell.Current.CurrentPage;
            if (currentPage?.BindingContext is INavigatedAware navigationAwareTarget)
            {
                navigationAwareTarget.OnNavigatedTo(parameters ?? new Dictionary<string, object>());
            }
        }
        public async Task<string?> GetPhotoPathAsync()
        {
           var photo = await MediaPicker.Default.PickPhotosAsync();
           if (photo[0] != null)
           {
               return photo[0].FullPath;
           }
           return null;
        }
    }

}
