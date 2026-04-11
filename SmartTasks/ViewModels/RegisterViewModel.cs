using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartTasks.Interfaces;

namespace SmartTasks.ViewModels
{
    public partial class RegisterViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;

        [ObservableProperty]
        public partial string Email { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Password { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string ConfirmPassword { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsSuccess { get; set; }

        public RegisterViewModel(IAuthService authService)
        {
            _authService = authService;
            Title = "Register";
        }

        [RelayCommand]
        private async Task Register()
        {
            var email = Email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email))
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

            if (Password.Length < 6)
            {
                IsSuccess = false;
                StatusMessage = "Password must be at least 6 characters.";
                return;
            }

            if (Password != ConfirmPassword)
            {
                IsSuccess = false;
                StatusMessage = "Passwords do not match.";
                return;
            }

            IsBusy = true;

            try
            {
                var result = await _authService.SignUpAsync(email, Password);
                IsSuccess = result.Success;
                StatusMessage = result.Message;

                if (result.Success)
                {
                    Password = string.Empty;
                    ConfirmPassword = string.Empty;
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}