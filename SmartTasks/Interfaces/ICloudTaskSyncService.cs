using SmartTasks.Models;

namespace SmartTasks.Interfaces
{
    public interface ICloudTaskSyncService
    {
        Task<(bool Success, string Message)> UploadAllTasksAsync(IEnumerable<TaskItem> tasks);
        Task<(bool Success, string Message, List<TaskItem> Tasks)> DownloadAllTasksAsync();
    }
}