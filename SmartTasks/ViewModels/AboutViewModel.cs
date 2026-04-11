namespace SmartTasks.ViewModels
{
    public class AboutViewModel : BaseViewModel
    {
        public string AppName => "SmartTasks";

        public string Version => "1.0";

        public string Description =>
            "SmartTasks is a .NET MAUI task management app that supports task creation, editing, deletion, search, statistics, local SQLite storage, and theme settings.";

        public string FeatureSummary =>
            "Main features: CRUD task management, search and filter, task statistics dashboard, SQLite persistence, validation, and theme switching.";

        public AboutViewModel()
        {
            Title = "About";
        }
    }
}