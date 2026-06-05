namespace Keeply.Core.Interfaces.Services;

public interface INavigatedAware
{
    void OnNavigatedTo(IDictionary<string, object> parameters);
}