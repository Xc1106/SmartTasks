using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using SmartTasks.Interfaces;

namespace SmartTasks.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;

        [ObservableProperty]
        public partial string Email { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Password { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsSuccess { get; set; }

        [ObservableProperty]
        public partial bool IsSignedIn { get; set; }

        [ObservableProperty]
        public partial string SignedInUser { get; set; } = string.Empty;

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService;
            Title = "Login";

            _authService.AuthStateChanged += OnAuthStateChanged;

            _ = RestoreSessionAsync();
        }

        private async Task RestoreSessionAsync()
        {
            var restored = await _authService.TryRestoreSessionAsync();
            UpdateAuthState();

            if (restored)
            {
                IsSuccess = true;
                StatusMessage = "Session restored successfully.";
            }
        }

        private void OnAuthStateChanged(object? sender, EventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(UpdateAuthState);
        }

        private void UpdateAuthState()
        {
            IsSignedIn = _authService.IsSignedIn;
            SignedInUser = _authService.CurrentUserEmail ?? string.Empty;
        }

        [RelayCommand]
        private async Task SignUp()
        {
            await HandleAuthAsync(() => _authService.SignUpAsync(Email.Trim(), Password));
        }

        [RelayCommand]
        private async Task SignIn()
        {
            await HandleAuthAsync(() => _authService.SignInAsync(Email.Trim(), Password));
        }

        [RelayCommand]
        private async Task SignOut()
        {
            await _authService.SignOutAsync();

            IsSuccess = true;
            StatusMessage = "Signed out successfully.";
            Password = string.Empty;
            UpdateAuthState();
        }

        private async Task HandleAuthAsync(Func<Task<(bool Success, string Message)>> action)
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                IsSuccess = false;
                StatusMessage = "Email is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                IsSuccess = false;
                StatusMessage = "Password is required.";
                return;
            }

            IsBusy = true;

            try
            {
                var result = await action();

                IsSuccess = result.Success;
                StatusMessage = result.Message;

                if (result.Success)
                {
                    Password = string.Empty;
                    UpdateAuthState();
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}