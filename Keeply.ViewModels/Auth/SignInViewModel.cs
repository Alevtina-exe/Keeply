using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;
using System.Text.RegularExpressions;

namespace Keeply.ViewModels.Auth;

public partial class SignInViewModel(
    IUserRepository userRepository,
    IInventoryRepository inventoryRepository,
    IShopListRepository shopListRepository,
    INavigationService navigationService) : BaseViewModel
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IInventoryRepository _inventoryRepository = inventoryRepository;
    private readonly IShopListRepository _shopListRepository = shopListRepository;
    private readonly INavigationService _navigationService = navigationService;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _isPasswordVisible;

    [ObservableProperty]
    private bool _isEmailInvalid;

    [ObservableProperty]
    private bool _isPasswordInvalid;

    [ObservableProperty]
    private bool _isErrorMessageVisible;

    [ObservableProperty]
    private string _eyeIcon = "eye.png";

    [RelayCommand]
    private void TogglePasswordVisibility()
    {
        IsPasswordVisible = !IsPasswordVisible;
        EyeIcon = IsPasswordVisible ? "eye_off.png" : "eye.png";
    }

    [RelayCommand]
    private async Task GoToSignUpPage() => await _navigationService.GoToPageAsync("SignUpPage"); 

    [RelayCommand]
    private async Task SignIn()
    {
        IsEmailInvalid = string.IsNullOrWhiteSpace(Email) || !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        IsPasswordInvalid = string.IsNullOrWhiteSpace(Password);
        IsErrorMessageVisible = false;

        if (IsEmailInvalid || IsPasswordInvalid) return;

        IsBusy = true;
        try
        {
            var user = await _userRepository.SignInAsync(Email, Password);
            if (user != null)
            {
                await _inventoryRepository.InitializeOfflineDataAsync(user.Id);
                await _shopListRepository.InitializeOfflineDataAsync(user.Id);
                await _navigationService.GoToPageAsync("//MainDashboardPage");
            }
            else
            {
                IsErrorMessageVisible = true;
            }
        }
        catch (Exception)
        {
            IsErrorMessageVisible = true;
        }
        finally
        {
            IsBusy = false;
        }
    }
}