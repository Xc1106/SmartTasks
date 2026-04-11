using SmartTasks.ViewModels;

namespace SmartTasks.Views;

public partial class CloudSyncPage : ContentPage
{
    public CloudSyncPage(CloudSyncViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}