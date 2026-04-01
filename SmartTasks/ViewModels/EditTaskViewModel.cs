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
            if (TaskId == 0)
            {
                StatusMessage = "No task selected.";
                return;
            }

            if (string.IsNullOrWhiteSpace(TaskTitle))
            {
                StatusMessage = "Please enter a task title.";
                return;
            }

            await _taskService.UpdateTaskAsync(new TaskItem
            {
                Id = TaskId,
                Title = TaskTitle,
                Description = Description,
                IsCompleted = IsCompleted,
                CreatedAt = CreatedAt
            });

            StatusMessage = "Task updated successfully.";
        }
    }
}