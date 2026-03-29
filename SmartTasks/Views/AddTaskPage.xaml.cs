using SmartTasks.ViewModels;

namespace SmartTasks.Views;

public partial class AddTaskPage : ContentPage
{
    public AddTaskPage()
    {
        InitializeComponent();
        BindingContext = new AddTaskViewModel();
    }
}