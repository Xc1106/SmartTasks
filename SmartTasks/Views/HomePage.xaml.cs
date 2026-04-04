using SmartTasks.Models;
using SmartTasks.ViewModels;

namespace SmartTasks.Views;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnEditTaskClicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is TaskItem task &&
            BindingContext is HomeViewModel viewModel &&
            viewModel.PrepareEditTask(task))
        {
            if (Parent is TabbedPage tabs && tabs.Children.Count > 3)
            {
                tabs.CurrentPage = tabs.Children[3];
            }
        }
    }
}