using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.ViewModels
{
    public partial class HomeViewModel : BaseViewModel
    {
        private readonly ITaskService _taskService;

        public ObservableCollection<TaskItem> Tasks => _taskService.Tasks;

        [ObservableProperty]
        public partial string SearchText { get; set; } = string.Empty;

        public HomeViewModel(ITaskService taskService)
        {
            _taskService = taskService;
            Title = "Home";
            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            await _taskService.InitializeAsync();
        }

        [RelayCommand]
        private async Task RefreshDemoData()
        {
            await _taskService.AddTaskAsync(new TaskItem
            {
                Title = "New demo task",
                Description = "This item was added from the Home page button.",
                IsCompleted = false
            });
        }

        [RelayCommand]
        private async Task ToggleCompletion(TaskItem task)
        {
            await _taskService.ToggleTaskCompletionAsync(task);
        }

        [RelayCommand]
        private async Task DeleteTask(TaskItem task)
        {
            await _taskService.DeleteTaskAsync(task);
        }

        public void PrepareEditTask(TaskItem task)
        {
            if (task is null)
                return;

            _taskService.EditingTask = new TaskItem
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt
            };
        }
    }
}