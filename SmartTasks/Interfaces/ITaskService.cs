using System.Collections.ObjectModel;
using SmartTasks.Models;

namespace SmartTasks.Interfaces
{
    public interface ITaskService
    {
        ObservableCollection<TaskItem> Tasks { get; }

        Task InitializeAsync();
        Task LoadTasksAsync();
        Task AddTaskAsync(TaskItem task);
        Task ToggleTaskCompletionAsync(TaskItem task);
        Task DeleteTaskAsync(TaskItem task);
    }
}