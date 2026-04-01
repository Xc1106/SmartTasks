using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.ViewModels
{
    public partial class AddTaskViewModel : BaseViewModel
    {
        private readonly ITaskService _taskService;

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

        public AddTaskViewModel(ITaskService taskService)
        {
            _taskService = taskService;
            Title = "Add Task";
            _ = _taskService.InitializeAsync();
        }

        [RelayCommand]
        private async Task AddTask()
        {
            if (string.IsNullOrWhiteSpace(TaskTitle))
            {
                StatusMessage = "Please enter a task title.";
                return;
            }

            await _taskService.AddTaskAsync(new TaskItem
            {
                Title = TaskTitle,
                Description = $"{Description} | Priority: {SelectedPriority} | Due: {DueDate:dd MMM yyyy} | Important: {IsImportant}",
                IsCompleted = false
            });

            StatusMessage = $"Task '{TaskTitle}' added successfully.";

            TaskTitle = string.Empty;
            Description = string.Empty;
            DueDate = DateTime.Today;
            SelectedPriority = "Medium";
            IsImportant = false;
        }
    }
}