using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using SmartTasks.Interfaces;

namespace SmartTasks.ViewModels
{
    public partial class SettingsViewModel : BaseViewModel
    {
        private readonly IThemeService _themeService;
        private readonly ICloudTaskSyncService _cloudTaskSyncService;
        private readonly ITaskService _taskService;
        private readonly IAuthService _authService;

        public IReadOnlyList<string> ThemeOptions => _themeService.Themes;

        [ObservableProperty]
        public partial string SelectedTheme { get; set; } = "System";

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsSuccess { get; set; }

        [ObservableProperty]
        public partial bool IsAuthenticated { get; set; }

        [ObservableProperty]
        public partial string CurrentUserEmail { get; set; } = string.Empty;

        public bool IsAuthenticationNoticeVisible => !IsAuthenticated;

        public SettingsViewModel(
            IThemeService themeService,
            ICloudTaskSyncService cloudTaskSyncService,
            ITaskService taskService,
            IAuthService authService)
        {
            _themeService = themeService;
            _cloudTaskSyncService = cloudTaskSyncService;
            _taskService = taskService;
            _authService = authService;

            Title = "Settings";
            SelectedTheme = _themeService.CurrentTheme;

            _authService.AuthStateChanged += OnAuthStateChanged;
            _ = InitializeAsync();
        }

        partial void OnIsAuthenticatedChanged(bool value)
        {
            OnPropertyChanged(nameof(IsAuthenticationNoticeVisible));
        }

        private async Task InitializeAsync()
        {
            await _taskService.InitializeAsync();
            await _authService.TryRestoreSessionAsync();
            UpdateAuthState();
        }

        private void OnAuthStateChanged(object? sender, EventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(UpdateAuthState);
        }

        private void UpdateAuthState()
        {
            IsAuthenticated = _authService.IsSignedIn;
            CurrentUserEmail = _authService.CurrentUserEmail ?? string.Empty;
        }

        [RelayCommand]
        private void SaveTheme()
        {
            _themeService.SetTheme(SelectedTheme);
            IsSuccess = true;
            StatusMessage = $"Theme changed to {SelectedTheme}.";
        }

        [RelayCommand]
        private void ResetTheme()
        {
            SelectedTheme = "System";
            _themeService.SetTheme(SelectedTheme);
            IsSuccess = true;
            StatusMessage = "Theme reset to System.";
        }

        [RelayCommand]
        private async Task UploadToCloud()
        {
            if (!IsAuthenticated)
            {
                IsSuccess = false;
                StatusMessage = "Please sign in first.";
                return;
            }

            await _taskService.InitializeAsync();

            var result = await _cloudTaskSyncService.UploadAllTasksAsync(_taskService.Tasks);

            IsSuccess = result.Success;
            StatusMessage = result.Message;
        }

        [RelayCommand]
        private async Task DownloadFromCloud()
        {
            if (!IsAuthenticated)
            {
                IsSuccess = false;
                StatusMessage = "Please sign in first.";
                return;
            }

            var result = await _cloudTaskSyncService.DownloadAllTasksAsync();

            if (!result.Success)
            {
                IsSuccess = false;
                StatusMessage = result.Message;
                return;
            }

            await _taskService.ReplaceAllTasksAsync(result.Tasks);

            IsSuccess = true;
            StatusMessage = $"Downloaded {result.Tasks.Count} task(s) from Firestore.";
        }
    }
}