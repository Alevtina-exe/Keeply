using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Keeply.Core.Entities;
using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;
using System.Collections.ObjectModel;

namespace Keeply.ViewModels.Auth;

public partial class ProfileViewModel : BaseViewModel
{
    private readonly IUserRepository _userRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly INavigationService _navigationService;
    private string _userId = string.Empty;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _avatarUrl = "default_avatar.png";

    [ObservableProperty]
    private int _newDaysBefore = 3;

    [ObservableProperty]
    private TimeSpan _newNotificationTime = new TimeSpan(9, 0, 0);

    public ObservableCollection<NotificationSetting> NotificationSettings { get; } = new();

    public ProfileViewModel(
        IUserRepository userRepository,
        INotificationRepository notificationRepository,
        INavigationService navigationService)
    {
        _userRepository = userRepository;
        _notificationRepository = notificationRepository;
        _navigationService = navigationService;

        _ = LoadUserData();  
    }

    private async Task LoadUserData()
    {
        var currentUser = _userRepository.GetCurrentUser();
        if (currentUser != null)
        {
            Username = currentUser.Username;
            Email = currentUser.Email;
            AvatarUrl = string.IsNullOrEmpty(currentUser.AvatarUrl) ? "default_avatar.png" : currentUser.AvatarUrl;
            _userId = currentUser.Id;

            await LoadNotificationSettingsAsync();
        }
    }

    private async Task LoadNotificationSettingsAsync()
    {
        var settings = await _notificationRepository.GetUserSettingsAsync(_userId);
        NotificationSettings.Clear();
        foreach (var setting in settings)
        {
            NotificationSettings.Add(setting);
        }
    }

    [RelayCommand]
    private async Task ChangeAvatar()
    {
        try
        {
            var photoPath = await _navigationService.GetPhotoPathAsync();

            if (photoPath == null) return;

            string remoteUrl = await _userRepository.UploadAvatarAsync(_userId, photoPath);
            if (!string.IsNullOrEmpty(remoteUrl)) AvatarUrl = remoteUrl;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при обновлении фото: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task AddNotification()
    {
        if (NewDaysBefore < 0) return;

        var newSetting = new NotificationSetting
        {
            UserId = _userId,
            DaysBeforeExpiration = NewDaysBefore,
            NotificationTime = NewNotificationTime
        };

        await _notificationRepository.AddSettingAsync(newSetting);
        NotificationSettings.Add(newSetting);
        await _notificationRepository.RescheduleAllUpdatesAsync(_userId);
    }

    [RelayCommand]
    private async Task DeleteNotification(string id)
    {
        if (string.IsNullOrEmpty(id)) return;

        await _notificationRepository.RemoveSettingAsync(id);
        var itemToRemove = NotificationSettings.FirstOrDefault(s => s.Id == id);
        if (itemToRemove != null) NotificationSettings.Remove(itemToRemove);
    }

    [RelayCommand]
    private async Task SignOut()
    {
        await _userRepository.SignOutAsync();
        await _notificationRepository.ClearAllSettings();
        await _navigationService.GoToPageAsync("//SignInPage");
    }
}