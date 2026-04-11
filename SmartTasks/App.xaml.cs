using Microsoft.Extensions.DependencyInjection;
using SmartTasks.Interfaces;
using SmartTasks.Views;

namespace SmartTasks;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;

    public App(IServiceProvider serviceProvider, IThemeService themeService)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
        themeService.ApplySavedTheme();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var tabs = new TabbedPage();

        tabs.Children.Add(_serviceProvider.GetRequiredService<LoginPage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<RegisterPage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<HomePage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<AddTaskPage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<EditTaskPage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<SettingsPage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<CloudSyncPage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<AboutPage>());

        return new Window(tabs);
    }
}