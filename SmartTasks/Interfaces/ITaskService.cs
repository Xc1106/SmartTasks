using System.Collections.ObjectModel;
using SmartTasks.Models;

namespace SmartTasks.Interfaces
{
    public interface ITaskService
    {
        ObservableCollection<TaskItem> Tasks { get; }

        void AddTask(TaskItem task);

        void LoadTasks();
    }
}