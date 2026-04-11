using Microsoft.Maui.Storage;
using SmartTasks.Interfaces;

namespace SmartTasks.Services
{
    public class ThemeService : IThemeService
    {
        private const string ThemePreferenceKey = "smarttasks_app_theme";

        public IReadOnlyList<string> Themes { get; } = new List<string>
        {
            "System",
            "Light",
            "Dark"
        };

        public string CurrentTheme =>
            Preferences.Default.Get(ThemePreferenceKey, "System");

        public void ApplySavedTheme()
        {
            ApplyTheme(CurrentTheme);
        }

        public void SetTheme(string themeName)
        {
            if (string.IsNullOrWhiteSpace(themeName))
            {
                themeName = "System";
            }

            Preferences.Default.Set(ThemePreferenceKey, themeName);
            ApplyTheme(themeName);
        }

        private static void ApplyTheme(string themeName)
        {
            if (Application.Current is null)
                return;

            Application.Current.UserAppTheme = themeName switch
            {
                "Light" => AppTheme.Light,
                "Dark" => AppTheme.Dark,
                _ => AppTheme.Unspecified
            };
        }
    }
}