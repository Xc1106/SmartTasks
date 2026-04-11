using Microsoft.Extensions.Logging;
using SmartTasks.Interfaces;
using SmartTasks.Services;
using SmartTasks.ViewModels;
using SmartTasks.Views;

namespace SmartTasks;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<HttpClient>();

        builder.Services.AddSingleton<ITaskService, TaskService>();
        builder.Services.AddSingleton<IThemeService, ThemeService>();
        builder.Services.AddSingleton<IAuthService, FirebaseAuthService>();
        builder.Services.AddSingleton<ICloudTaskSyncService, FirestoreTaskSyncService>();

        builder.Services.AddSingleton<LoginViewModel>();
        builder.Services.AddSingleton<RegisterViewModel>();
        builder.Services.AddSingleton<HomeViewModel>();
        builder.Services.AddSingleton<AddTaskViewModel>();
        builder.Services.AddSingleton<EditTaskViewModel>();
        builder.Services.AddSingleton<SettingsViewModel>();
        builder.Services.AddSingleton<CloudSyncViewModel>();
        builder.Services.AddSingleton<AboutViewModel>();

        builder.Services.AddSingleton<LoginPage>();
        builder.Services.AddSingleton<RegisterPage>();
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<AddTaskPage>();
        builder.Services.AddSingleton<EditTaskPage>();
        builder.Services.AddSingleton<SettingsPage>();
        builder.Services.AddSingleton<CloudSyncPage>();
        builder.Services.AddSingleton<AboutPage>();

#if DEBUG
        // builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}