namespace SmartTasks.Models
{
    public class AuthSession
    {
        public string Email { get; set; } = string.Empty;
        public string IdToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string LocalId { get; set; } = string.Empty;
        public string ExpiresIn { get; set; } = string.Empty;
    }
}