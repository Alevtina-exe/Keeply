using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Keeply.Core.Entities;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;
using System.Text.RegularExpressions;

namespace Keeply.ViewModels.Auth;

public partial class SignUpViewModel : BaseViewModel 
{
    private readonly IUserRepository _userRepository;
    private readonly INavigationService _navigationService;

    [ObservableProperty] 
    private string _username = string.Empty;
    [ObservableProperty] 
    private string _email = string.Empty;
    [ObservableProperty] 
    private string _password = string.Empty;
    [ObservableProperty] 
    private string _confirmPassword = string.Empty;

    [ObservableProperty] 
    private string _eyeIcon = "eye.png";
    [ObservableProperty] 
    private string _secEyeIcon = "eye.png";

    [ObservableProperty] 
    private bool _isPasswordVisible;
    [ObservableProperty] 
    private bool _isSecPasswordVisible;
    [ObservableProperty] 
    private bool _isErrorMessageVisible;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SignUpCommand))] 
    private bool _isUsernameInvalid;
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SignUpCommand))] 
    private bool _isEmailInvalid;
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SignUpCommand))] 
    private bool _isPasswordInvalid;
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SignUpCommand))] 
    private bool _isConfirmPasswordInvalid;

    public SignUpViewModel(IUserRepository userRepository, 
        INavigationService navigationService)
    {
        _userRepository = userRepository;
        _navigationService = navigationService;
    }

    partial void OnUsernameChanged(string value) => ValidateUsername(value);
    partial void OnEmailChanged(string value) => ValidateEmail(value);
    partial void OnPasswordChanged(string value) { ValidatePassword(value); ValidateConfirmPassword(ConfirmPassword); }
    partial void OnConfirmPasswordChanged(string value) => ValidateConfirmPassword(value);

    private void ValidateUsername(string value) => IsUsernameInvalid = !string.IsNullOrWhiteSpace(value) && !Regex.IsMatch(value, @"^[a-zA-Zа-яА-ЯёЁ _]{1,20}$");
    private void ValidateEmail(string value) => IsEmailInvalid = !string.IsNullOrWhiteSpace(value) && !Regex.IsMatch(value, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
    private void ValidatePassword(string value) => IsPasswordInvalid = !string.IsNullOrWhiteSpace(value) && !Regex.IsMatch(value, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$");
    private void ValidateConfirmPassword(string value) => IsConfirmPasswordInvalid = !string.IsNullOrWhiteSpace(value) && value != Password;

    [RelayCommand(CanExecute = nameof(CanSignUp))]
    private async Task SignUp()
    {
        IsErrorMessageVisible = false;
        try
        {
            var newUser = new User { Username = Username, Email = Email, Password = Password };
            await _userRepository.AddAsync(newUser);
            await _navigationService.GoToPageAsync("//MainDashboardPage");
        }
        catch { IsErrorMessageVisible = true; }
    }

    private bool CanSignUp() =>
        !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Email) &&
        !string.IsNullOrWhiteSpace(Password) && !string.IsNullOrWhiteSpace(ConfirmPassword) &&
        !IsUsernameInvalid && !IsEmailInvalid && !IsPasswordInvalid && !IsConfirmPasswordInvalid;

    [RelayCommand]
    private void TogglePasswordVisibility()
    {
        IsPasswordVisible = !IsPasswordVisible;
        EyeIcon = IsPasswordVisible ? "eye_off.png" : "eye.png";
    }

    [RelayCommand]
    private void ToggleSecPasswordVisibility()
    {
        IsSecPasswordVisible = !IsSecPasswordVisible;
        SecEyeIcon = IsSecPasswordVisible ? "eye_off.png" : "eye.png";
    }
}