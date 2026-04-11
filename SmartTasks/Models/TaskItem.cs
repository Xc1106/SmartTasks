using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace SmartTasks.Models
{
    public class TaskItem : ObservableObject
    {
        private int id;
        private string title = string.Empty;
        private string description = string.Empty;
        private bool isCompleted;
        private DateTime createdAt = DateTime.Now;

        [PrimaryKey, AutoIncrement]
        public int Id
        {
            get => id;
            set => SetProperty(ref id, value);
        }

        public string Title
        {
            get => title;
            set => SetProperty(ref title, value);
        }

        public string Description
        {
            get => description;
            set => SetProperty(ref description, value);
        }

        public bool IsCompleted
        {
            get => isCompleted;
            set => SetProperty(ref isCompleted, value);
        }

        public DateTime CreatedAt
        {
            get => createdAt;
            set => SetProperty(ref createdAt, value);
        }
    }
}