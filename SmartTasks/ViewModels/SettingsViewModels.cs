using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartTasks.Interfaces;

namespace SmartTasks.ViewModels
{
    public partial class SettingsViewModel : BaseViewModel
    {
        private readonly IThemeService _themeService;

        public IReadOnlyList<string> ThemeOptions => _themeService.Themes;

        [ObservableProperty]
        public partial string SelectedTheme { get; set; } = "System";

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        public SettingsViewModel(IThemeService themeService)
        {
            _themeService = themeService;
            Title = "Settings";
            SelectedTheme = _themeService.CurrentTheme;
        }

        [RelayCommand]
        private void SaveTheme()
        {
            _themeService.SetTheme(SelectedTheme);
            StatusMessage = $"Theme changed to {SelectedTheme}.";
        }

        [RelayCommand]
        private void ResetTheme()
        {
            SelectedTheme = "System";
            _themeService.SetTheme(SelectedTheme);
            StatusMessage = "Theme reset to System.";
        }
    }
}