using CommunityToolkit.Mvvm.ComponentModel;

namespace Keeply.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isBusy;
}