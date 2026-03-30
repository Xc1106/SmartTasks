using System.Collections.ObjectModel;
using SmartTasks.Models;

namespace SmartTasks.Interfaces
{
    public interface ITaskService
    {
        ObservableCollection<TaskItem> Tasks { get; }

        void LoadTasks();
        void AddTask(TaskItem task);
        void ToggleTaskCompletion(TaskItem task);
        void DeleteTask(TaskItem task);
    }
}