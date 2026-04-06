namespace SmartTasks.Interfaces
{
    public interface IAuthService
    {
        event EventHandler? AuthStateChanged;

        bool IsSignedIn { get; }
        string? CurrentUserEmail { get; }
        string? CurrentUserId { get; }
        string? CurrentIdToken { get; }

        Task<(bool Success, string Message)> SignUpAsync(string email, string password);
        Task<(bool Success, string Message)> SignInAsync(string email, string password);
        Task SignOutAsync();
        Task<bool> TryRestoreSessionAsync();
    }
}