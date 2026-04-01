using Microsoft.Extensions.DependencyInjection;
using SmartTasks.Views;

namespace SmartTasks;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;

    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var tabs = new TabbedPage();

        tabs.Children.Add(_serviceProvider.GetRequiredService<LoginPage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<HomePage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<AddTaskPage>());
        tabs.Children.Add(_serviceProvider.GetRequiredService<EditTaskPage>());

        return new Window(tabs);
    }
}