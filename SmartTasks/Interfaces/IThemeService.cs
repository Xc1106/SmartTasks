namespace SmartTasks.Interfaces
{
    public interface IThemeService
    {
        string CurrentTheme { get; }
        IReadOnlyList<string> Themes { get; }

        void ApplySavedTheme();
        void SetTheme(string themeName);
    }
}