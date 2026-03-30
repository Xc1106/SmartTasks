using System.Collections.ObjectModel;
using System.Text.Json;
using Microsoft.Maui.Storage;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.Services
{
    public class TaskService : ITaskService
    {
        private const string StorageKey = "smarttasks_saved_tasks";

        public ObservableCollection<TaskItem> Tasks { get; } = new();

        public TaskService()
        {
            LoadTasks();
        }

        public void LoadTasks()
        {
            Tasks.Clear();

            var savedJson = Preferences.Default.Get(StorageKey, string.Empty);

            if (!string.IsNullOrWhiteSpace(savedJson))
            {
                try
                {
                    var savedTasks = JsonSerializer.Deserialize<List<TaskItem>>(savedJson);

                    if (savedTasks is not null && savedTasks.Count > 0)
                    {
                        foreach (var task in savedTasks)
                        {
                            Tasks.Add(task);
                        }

                        return;
                    }
                }
                catch
                {
                }
            }

            LoadDefaultTasks();
            SaveTasks();
        }

        public void AddTask(TaskItem task)
        {
            task.Id = Tasks.Count > 0 ? Tasks.Max(t => t.Id) + 1 : 1;
            task.CreatedAt = DateTime.Now;

            Tasks.Add(task);
            SaveTasks();
        }

        public void ToggleTaskCompletion(TaskItem task)
        {
            if (task is null)
                return;

            task.IsCompleted = !task.IsCompleted;
            SaveTasks();
        }

        public void DeleteTask(TaskItem task)
        {
            if (task is null)
                return;

            Tasks.Remove(task);
            SaveTasks();
        }

        private void LoadDefaultTasks()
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

        private void SaveTasks()
        {
            var json = JsonSerializer.Serialize(Tasks);
            Preferences.Default.Set(StorageKey, json);
        }
    }
}