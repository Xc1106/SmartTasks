using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.ViewModels
{
    public partial class HomeViewModel : BaseViewModel
    {
        private readonly ITaskService _taskService;
        private readonly IAuthService _authService;

        public ObservableCollection<TaskItem> Tasks => _taskService.Tasks;

        public ObservableCollection<TaskItem> FilteredTasks { get; } = new();

        [ObservableProperty]
        public partial string SearchText { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsEmptyStateVisible { get; set; }

        [ObservableProperty]
        public partial bool IsAuthenticated { get; set; }

        [ObservableProperty]
        public partial string CurrentUserEmail { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string StatusMessage { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsStatusError { get; set; }

        public bool IsAuthenticationNoticeVisible => !IsAuthenticated;

        public int TotalTasksCount => Tasks.Count;

        public int CompletedTasksCount => Tasks.Count(t => t.IsCompleted);

        public int PendingTasksCount => Tasks.Count(t => !t.IsCompleted);

        public HomeViewModel(ITaskService taskService, IAuthService authService)
        {
            _taskService = taskService;
            _authService = authService;
            Title = "Home";

            Tasks.CollectionChanged += OnTasksCollectionChanged;
            _authService.AuthStateChanged += OnAuthStateChanged;

            foreach (var task in Tasks)
            {
                task.PropertyChanged += OnTaskPropertyChanged;
            }

            _ = InitializeAsync();
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        partial void OnIsAuthenticatedChanged(bool value)
        {
            OnPropertyChanged(nameof(IsAuthenticationNoticeVisible));
        }

        private async Task InitializeAsync()
        {
            await _taskService.InitializeAsync();
            await _authService.TryRestoreSessionAsync();

            HookTaskEvents();
            UpdateAuthState();
            ApplyFilter();
            RefreshStatistics();
        }

        private void OnAuthStateChanged(object? sender, EventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(UpdateAuthState);
        }

        private void UpdateAuthState()
        {
            IsAuthenticated = _authService.IsSignedIn;
            CurrentUserEmail = _authService.CurrentUserEmail ?? string.Empty;

            if (IsAuthenticated && IsStatusError && StatusMessage == "Please sign in first to manage tasks.")
            {
                IsStatusError = false;
                StatusMessage = string.Empty;
            }
        }

        private bool RequireAuthentication()
        {
            if (IsAuthenticated)
                return true;

            IsStatusError = true;
            StatusMessage = "Please sign in first to manage tasks.";
            return false;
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
            if (!RequireAuthentication())
                return;

            await _taskService.AddTaskAsync(new TaskItem
            {
                Title = "New demo task",
                Description = "This item was added from the Home page button.",
                IsCompleted = false
            });

            IsStatusError = false;
            StatusMessage = "Demo task added.";
            ApplyFilter();
            RefreshStatistics();
        }

        [RelayCommand]
        private async Task ToggleCompletion(TaskItem task)
        {
            if (!RequireAuthentication())
                return;

            await _taskService.ToggleTaskCompletionAsync(task);
            IsStatusError = false;
            StatusMessage = "Task status updated.";
            ApplyFilter();
            RefreshStatistics();
        }

        [RelayCommand]
        private async Task DeleteTask(TaskItem task)
        {
            if (!RequireAuthentication())
                return;

            await _taskService.DeleteTaskAsync(task);
            IsStatusError = false;
            StatusMessage = "Task deleted.";
            ApplyFilter();
            RefreshStatistics();
        }

        public bool PrepareEditTask(TaskItem task)
        {
            if (!RequireAuthentication())
                return false;

            _taskService.EditingTask = new TaskItem
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt
            };

            IsStatusError = false;
            StatusMessage = "Task loaded for editing.";
            return true;
        }
    }
}