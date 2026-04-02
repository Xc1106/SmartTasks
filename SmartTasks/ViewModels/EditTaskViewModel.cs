using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.ViewModels
{
    public partial class EditTaskViewModel : BaseViewModel
    {
        private readonly ITaskService _taskService;

        [ObservableProperty]
        public partial int TaskId { get; set; }

        [ObservableProperty]
        public partial string TaskTitle { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string Description { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsCompleted { get; set; }

        [ObservableProperty]
        public partial DateTime CreatedAt { get; set; }

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsSuccess { get; set; }

        public EditTaskViewModel(ITaskService taskService)
        {
            _taskService = taskService;
            Title = "Edit Task";
        }

        public void LoadSelectedTask()
        {
            var task = _taskService.EditingTask;

            if (task is null)
            {
                IsSuccess = false;
                StatusMessage = "Please select a task from Home page first.";
                TaskId = 0;
                TaskTitle = string.Empty;
                Description = string.Empty;
                IsCompleted = false;
                CreatedAt = DateTime.Now;
                return;
            }

            TaskId = task.Id;
            TaskTitle = task.Title;
            Description = task.Description;
            IsCompleted = task.IsCompleted;
            CreatedAt = task.CreatedAt;
            StatusMessage = string.Empty;
        }

        [RelayCommand]
        private async Task SaveChanges()
        {
            var cleanedTitle = TaskTitle?.Trim() ?? string.Empty;
            var cleanedDescription = Description?.Trim() ?? string.Empty;

            if (TaskId == 0)
            {
                IsSuccess = false;
                StatusMessage = "No task selected.";
                return;
            }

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

            await _taskService.UpdateTaskAsync(new TaskItem
            {
                Id = TaskId,
                Title = cleanedTitle,
                Description = cleanedDescription,
                IsCompleted = IsCompleted,
                CreatedAt = CreatedAt
            });

            IsSuccess = true;
            StatusMessage = "Task updated successfully.";
        }
    }
}