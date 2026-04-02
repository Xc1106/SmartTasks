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

        public ObservableCollection<TaskItem> FilteredTasks { get; } = new();

        [ObservableProperty]
        public partial string SearchText { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsEmptyStateVisible { get; set; }

        public HomeViewModel(ITaskService taskService)
        {
            _taskService = taskService;
            Title = "Home";
            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            await _taskService.InitializeAsync();
            ApplyFilter();
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            FilteredTasks.Clear();

            var keyword = SearchText?.Trim().ToLower() ?? string.Empty;

            var source = string.IsNullOrWhiteSpace(keyword)
                ? Tasks
                : new ObservableCollection<TaskItem>(
                    Tasks.Where(t =>
                        (!string.IsNullOrWhiteSpace(t.Title) && t.Title.ToLower().Contains(keyword)) ||
                        (!string.IsNullOrWhiteSpace(t.Description) && t.Description.ToLower().Contains(keyword)))
                  );

            foreach (var task in source)
            {
                FilteredTasks.Add(task);
            }

            IsEmptyStateVisible = FilteredTasks.Count == 0;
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

            ApplyFilter();
        }

        [RelayCommand]
        private async Task ToggleCompletion(TaskItem task)
        {
            await _taskService.ToggleTaskCompletionAsync(task);
            ApplyFilter();
        }

        [RelayCommand]
        private async Task DeleteTask(TaskItem task)
        {
            await _taskService.DeleteTaskAsync(task);
            ApplyFilter();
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