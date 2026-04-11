using System.Collections.ObjectModel;
using SmartTasks.Models;

namespace SmartTasks.Interfaces
{
    public interface ITaskService
    {
        ObservableCollection<TaskItem> Tasks { get; }
        TaskItem? EditingTask { get; set; }

        Task InitializeAsync();
        Task LoadTasksAsync();
        Task AddTaskAsync(TaskItem task);
        Task ToggleTaskCompletionAsync(TaskItem task);
        Task DeleteTaskAsync(TaskItem task);
        Task UpdateTaskAsync(TaskItem task);
        Task ReplaceAllTasksAsync(IEnumerable<TaskItem> tasks);
    }
}