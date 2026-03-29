using SmartTasks.Views;

namespace SmartTasks;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var tabs = new TabbedPage();

        tabs.Children.Add(new LoginPage { Title = "Login" });
        tabs.Children.Add(new HomePage { Title = "Home" });
        tabs.Children.Add(new AddTaskPage { Title = "Add Task" });

        return new Window(tabs);
    }
}