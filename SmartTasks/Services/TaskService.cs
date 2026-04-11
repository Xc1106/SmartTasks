using System.Collections.ObjectModel;
using SQLite;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.Services
{
    public class TaskService : ITaskService
    {
        private SQLiteAsyncConnection? _database;
        private bool _isInitialized;

        public ObservableCollection<TaskItem> Tasks { get; } = new();

        public TaskItem? EditingTask { get; set; }

        public async Task InitializeAsync()
        {
            if (_isInitialized)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "smarttasks.db");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<TaskItem>();
            _isInitialized = true;

            await LoadTasksAsync();

            if (Tasks.Count == 0)
            {
                await AddTaskAsync(new TaskItem
                {
                    Title = "Finish MAUI setup",
                    Description = "Create the project structure and push the first commits.",
                    IsCompleted = true,
                    CreatedAt = DateTime.Now.AddDays(-1)
                });

                await AddTaskAsync(new TaskItem
                {
                    Title = "Build task pages",
                    Description = "Create Login, Home, and Add Task pages.",
                    IsCompleted = false,
                    CreatedAt = DateTime.Now
                });
            }
        }

        public async Task LoadTasksAsync()
        {
            if (_database is null)
                return;

            Tasks.Clear();

            var items = await _database.Table<TaskItem>()
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            foreach (var item in items)
            {
                Tasks.Add(item);
            }
        }

        public async Task AddTaskAsync(TaskItem task)
        {
            if (_database is null)
                return;

            task.CreatedAt = DateTime.Now;
            await _database.InsertAsync(task);
            await LoadTasksAsync();
        }

        public async Task ToggleTaskCompletionAsync(TaskItem task)
        {
            if (_database is null || task is null)
                return;

            task.IsCompleted = !task.IsCompleted;
            await _database.UpdateAsync(task);
            await LoadTasksAsync();
        }

        public async Task DeleteTaskAsync(TaskItem task)
        {
            if (_database is null || task is null)
                return;

            await _database.DeleteAsync(task);
            await LoadTasksAsync();
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            if (_database is null || task is null)
                return;

            await _database.UpdateAsync(task);
            await LoadTasksAsync();
            EditingTask = null;
        }

        public async Task ReplaceAllTasksAsync(IEnumerable<TaskItem> tasks)
        {
            if (_database is null)
                return;

            await _database.DeleteAllAsync<TaskItem>();

            foreach (var task in tasks.OrderBy(t => t.Id))
            {
                await _database.InsertOrReplaceAsync(task);
            }

            await LoadTasksAsync();
        }
    }
}