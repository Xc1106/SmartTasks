using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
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

        public int TotalTasksCount => Tasks.Count;

        public int CompletedTasksCount => Tasks.Count(t => t.IsCompleted);

        public int PendingTasksCount => Tasks.Count(t => !t.IsCompleted);

        public HomeViewModel(ITaskService taskService)
        {
            _taskService = taskService;
            Title = "Home";

            Tasks.CollectionChanged += OnTasksCollectionChanged;

            foreach (var task in Tasks)
            {
                task.PropertyChanged += OnTaskPropertyChanged;
            }

            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            await _taskService.InitializeAsync();
            HookTaskEvents();
            ApplyFilter();
            RefreshStatistics();
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        private void OnTasksCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems is not null)
            {
                foreach (TaskItem task in e.NewItems)
                {
                    task.PropertyChanged += OnTaskPropertyChanged;
                }
            }

            if (e.OldItems is not null)
            {
                foreach (TaskItem task in e.OldItems)
                {
                    task.PropertyChanged -= OnTaskPropertyChanged;
                }
            }

            ApplyFilter();
            RefreshStatistics();
        }

        private void OnTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsCompleted) ||
                e.PropertyName == nameof(TaskItem.Title) ||
                e.PropertyName == nameof(TaskItem.Description))
            {
                ApplyFilter();
                RefreshStatistics();
            }
        }

        private void HookTaskEvents()
        {
            foreach (var task in Tasks)
            {
                task.PropertyChanged -= OnTaskPropertyChanged;
                task.PropertyChanged += OnTaskPropertyChanged;
            }
        }

        private void RefreshStatistics()
        {
            OnPropertyChanged(nameof(TotalTasksCount));
            OnPropertyChanged(nameof(CompletedTasksCount));
            OnPropertyChanged(nameof(PendingTasksCount));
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
            RefreshStatistics();
        }

        [RelayCommand]
        private async Task ToggleCompletion(TaskItem task)
        {
            await _taskService.ToggleTaskCompletionAsync(task);
            ApplyFilter();
            RefreshStatistics();
        }

        [RelayCommand]
        private async Task DeleteTask(TaskItem task)
        {
            await _taskService.DeleteTaskAsync(task);
            ApplyFilter();
            RefreshStatistics();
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