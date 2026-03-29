using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SmartTasks.ViewModels
{
    public partial class AddTaskViewModel : BaseViewModel
    {
        public List<string> Priorities { get; } = new() { "Low", "Medium", "High" };

        [ObservableProperty]
        public partial string TaskTitle { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Description { get; set; } = string.Empty;

        [ObservableProperty]
        public partial DateTime DueDate { get; set; } = DateTime.Today;

        [ObservableProperty]
        public partial string SelectedPriority { get; set; } = "Medium";

        [ObservableProperty]
        public partial bool IsImportant { get; set; }

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        public AddTaskViewModel()
        {
            Title = "Add Task";
        }

        [RelayCommand]
        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(TaskTitle))
            {
                StatusMessage = "Please enter a task title.";
                return;
            }

            StatusMessage = $"Task '{TaskTitle}' created locally.";

            TaskTitle = string.Empty;
            Description = string.Empty;
            DueDate = DateTime.Today;
            SelectedPriority = "Medium";
            IsImportant = false;
        }
    }
}