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
        }

        [RelayCommand]
        private void RefreshDemoData()
        {
            _taskService.AddTask(new TaskItem
            {
                Title = "New demo task",
                Description = "This item was added from the Home page button.",
                IsCompleted = false
            });
        }

        [RelayCommand]
        private void ToggleCompletion(TaskItem task)
        {
            _taskService.ToggleTaskCompletion(task);
        }

        [RelayCommand]
        private void DeleteTask(TaskItem task)
        {
            _taskService.DeleteTask(task);
        }
    }
}