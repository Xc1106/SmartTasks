using System.Collections.ObjectModel;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.Services
{
    public class TaskService : ITaskService
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new();

        public TaskService()
        {
            Tasks.Add(new TaskItem
            {
                Id = 1,
                Title = "Finish MAUI setup",
                Description = "Create the project structure and push the first commits.",
                IsCompleted = true,
                CreatedAt = DateTime.Now.AddDays(-1)
            });

            Tasks.Add(new TaskItem
            {
                Id = 2,
                Title = "Build task pages",
                Description = "Create Login, Home, and Add Task pages.",
                IsCompleted = false,
                CreatedAt = DateTime.Now
            });
        }

        public void AddTask(TaskItem task)
        {
            task.Id = Tasks.Count + 1;
            task.CreatedAt = DateTime.Now;
            Tasks.Add(task);
        }
    }
}