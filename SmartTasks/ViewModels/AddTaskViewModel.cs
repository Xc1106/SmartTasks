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

        [ObservableProperty]
        public partial bool IsSuccess { get; set; }

        public AddTaskViewModel(ITaskService taskService)
        {
            _taskService = taskService;
            Title = "Add Task";
            _ = _taskService.InitializeAsync();
        }

        [RelayCommand]
        private async Task AddTask()
        {
            var cleanedTitle = TaskTitle?.Trim() ?? string.Empty;
            var cleanedDescription = Description?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanedTitle))
            {
                IsSuccess = false;
                StatusMessage = "Task title is required.";
                return;
            }

            if (cleanedTitle.Length < 3)
            {
                IsSuccess = false;
                StatusMessage = "Task title must be at least 3 characters.";
                return;
            }

            if (cleanedTitle.Length > 50)
            {
                IsSuccess = false;
                StatusMessage = "Task title must be 50 characters or fewer.";
                return;
            }

            if (string.IsNullOrWhiteSpace(cleanedDescription))
            {
                cleanedDescription = "No description provided.";
            }

            await _taskService.AddTaskAsync(new TaskItem
            {
                Title = cleanedTitle,
                Description = $"{cleanedDescription} | Priority: {SelectedPriority} | Due: {DueDate:dd MMM yyyy} | Important: {IsImportant}",
                IsCompleted = false
            });

            IsSuccess = true;
            StatusMessage = $"Task '{cleanedTitle}' added successfully.";

            TaskTitle = string.Empty;
            Description = string.Empty;
            DueDate = DateTime.Today;
            SelectedPriority = "Medium";
            IsImportant = false;
        }
    }
}