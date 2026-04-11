using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.ViewModels
{
    public partial class EditTaskViewModel : BaseViewModel
    {
        private readonly ITaskService _taskService;
        private readonly IAuthService _authService;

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

        [ObservableProperty]
        public partial bool IsAuthenticated { get; set; }

        [ObservableProperty]
        public partial string CurrentUserEmail { get; set; } = string.Empty;

        public bool IsAuthenticationNoticeVisible => !IsAuthenticated;

        public EditTaskViewModel(ITaskService taskService, IAuthService authService)
        {
            _taskService = taskService;
            _authService = authService;
            Title = "Edit Task";

            _authService.AuthStateChanged += OnAuthStateChanged;

            _ = InitializeAsync();
        }

        partial void OnIsAuthenticatedChanged(bool value)
        {
            OnPropertyChanged(nameof(IsAuthenticationNoticeVisible));
        }

        private async Task InitializeAsync()
        {
            await _taskService.InitializeAsync();
            await _authService.TryRestoreSessionAsync();
            UpdateAuthState();
        }

        private void OnAuthStateChanged(object? sender, EventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(UpdateAuthState);
        }

        private void UpdateAuthState()
        {
            IsAuthenticated = _authService.IsSignedIn;
            CurrentUserEmail = _authService.CurrentUserEmail ?? string.Empty;
        }

        public void LoadSelectedTask()
        {
            if (!IsAuthenticated)
            {
                IsSuccess = false;
                StatusMessage = "Please sign in before editing tasks.";
                TaskId = 0;
                return;
            }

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
            if (!IsAuthenticated)
            {
                IsSuccess = false;
                StatusMessage = "Please sign in before saving changes.";
                return;
            }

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