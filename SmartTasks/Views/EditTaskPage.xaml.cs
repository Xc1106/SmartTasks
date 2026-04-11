using SmartTasks.ViewModels;

namespace SmartTasks.Views;

public partial class EditTaskPage : ContentPage
{
    public EditTaskPage(EditTaskViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EditTaskViewModel viewModel)
        {
            viewModel.LoadSelectedTask();
        }
    }
}