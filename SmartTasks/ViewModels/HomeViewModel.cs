using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartTasks.Models;

namespace SmartTasks.ViewModels
{
    public partial class HomeViewModel : BaseViewModel
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new();

        [ObservableProperty]
        public partial string SearchText { get; set; } = string.Empty;

        public HomeViewModel()
        {
            Title = "Home";

            Tasks.Add(new TaskItem
            {
                Id = 1,
                Title = "Finish MAUI setup",
                Description = "Create the project structure and first commit.",
                IsCompleted = true,
                CreatedAt = DateTime.Now.AddDays(-1)
            });

            Tasks.Add(new TaskItem
            {
                Id = 2,
                Title = "Build login page",
                Description = "Create a simple login screen with MVVM binding.",
                IsCompleted = false,
                CreatedAt = DateTime.Now
            });

            Tasks.Add(new TaskItem
            {
                Id = 3,
                Title = "Prepare add task page",
                Description = "Design UI for creating a new task.",
                IsCompleted = false,
                CreatedAt = DateTime.Now
            });
        }

        [RelayCommand]
        private void RefreshDemoData()
        {
            Tasks.Add(new TaskItem
            {
                Id = Tasks.Count + 1,
                Title = "New demo task",
                Description = "This item was added from the refresh button.",
                IsCompleted = false,
                CreatedAt = DateTime.Now
            });
        }
    }
}