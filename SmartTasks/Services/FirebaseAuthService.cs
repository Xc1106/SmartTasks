using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Maui.Storage;
using SmartTasks.Interfaces;

namespace SmartTasks.Services
{
    public class FirebaseAuthService : IAuthService
    {
        private const string FirebaseApiKey = "AIzaSyCNy4WQG445zJKRqHSYPk5KZngNfkrgB2s";

        private const string EmailKey = "auth_email";
        private const string IdTokenKey = "auth_id_token";
        private const string RefreshTokenKey = "auth_refresh_token";
        private const string LocalIdKey = "auth_local_id";
        private const string ExpiresInKey = "auth_expires_in";

        private readonly HttpClient _httpClient;

        public event EventHandler? AuthStateChanged;

        public bool IsSignedIn { get; private set; }

        public string? CurrentUserEmail { get; private set; }

        public string? CurrentUserId { get; private set; }

        public string? CurrentIdToken { get; private set; }

        public FirebaseAuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(bool Success, string Message)> SignUpAsync(string email, string password)
        {
            return await SendAuthRequestAsync(
                $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={FirebaseApiKey}",
                email,
                password,
                "Account created successfully.");
        }

        public async Task<(bool Success, string Message)> SignInAsync(string email, string password)
        {
            return await SendAuthRequestAsync(
                $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={FirebaseApiKey}",
                email,
                password,
                "Signed in successfully.");
        }

        public async Task SignOutAsync()
        {
            SecureStorage.Default.Remove(EmailKey);
            SecureStorage.Default.Remove(IdTokenKey);
            SecureStorage.Default.Remove(RefreshTokenKey);
            SecureStorage.Default.Remove(LocalIdKey);
            SecureStorage.Default.Remove(ExpiresInKey);

            CurrentUserEmail = null;
            CurrentUserId = null;
            CurrentIdToken = null;
            IsSignedIn = false;

            RaiseAuthStateChanged();

            await Task.CompletedTask;
        }

        public async Task<bool> TryRestoreSessionAsync()
        {
            var email = await SecureStorage.Default.GetAsync(EmailKey);
            var idToken = await SecureStorage.Default.GetAsync(IdTokenKey);
            var localId = await SecureStorage.Default.GetAsync(LocalIdKey);

            if (!string.IsNullOrWhiteSpace(email) &&
                !string.IsNullOrWhiteSpace(idToken) &&
                !string.IsNullOrWhiteSpace(localId))
            {
                CurrentUserEmail = email;
                CurrentUserId = localId;
                CurrentIdToken = idToken;
                IsSignedIn = true;
                RaiseAuthStateChanged();
                return true;
            }

            CurrentUserEmail = null;
            CurrentUserId = null;
            CurrentIdToken = null;
            IsSignedIn = false;
            RaiseAuthStateChanged();
            return false;
        }

        private async Task<(bool Success, string Message)> SendAuthRequestAsync(
            string url,
            string email,
            string password,
            string successMessage)
        {
            try
            {
                var payload = new FirebaseAuthRequest
                {
                    Email = email,
                    Password = password,
                    ReturnSecureToken = true
                };

                var response = await _httpClient.PostAsJsonAsync(url, payload);

                if (response.IsSuccessStatusCode)
                {
                    var authResponse = await response.Content.ReadFromJsonAsync<FirebaseAuthResponse>();

                    if (authResponse is null || string.IsNullOrWhiteSpace(authResponse.IdToken))
                    {
                        return (false, "Authentication response was empty.");
                    }

                    await SecureStorage.Default.SetAsync(EmailKey, authResponse.Email ?? email);
                    await SecureStorage.Default.SetAsync(IdTokenKey, authResponse.IdToken ?? string.Empty);
                    await SecureStorage.Default.SetAsync(RefreshTokenKey, authResponse.RefreshToken ?? string.Empty);
                    await SecureStorage.Default.SetAsync(LocalIdKey, authResponse.LocalId ?? string.Empty);
                    await SecureStorage.Default.SetAsync(ExpiresInKey, authResponse.ExpiresIn ?? string.Empty);

                    CurrentUserEmail = authResponse.Email ?? email;
                    CurrentUserId = authResponse.LocalId ?? string.Empty;
                    CurrentIdToken = authResponse.IdToken ?? string.Empty;
                    IsSignedIn = true;

                    RaiseAuthStateChanged();

                    return (true, successMessage);
                }

                var error = await response.Content.ReadFromJsonAsync<FirebaseErrorEnvelope>();
                var message = error?.Error?.Message ?? "Authentication failed.";

                return (false, message);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        private void RaiseAuthStateChanged()
        {
            AuthStateChanged?.Invoke(this, EventArgs.Empty);
        }

        private class FirebaseAuthRequest
        {
            [JsonPropertyName("email")]
            public string Email { get; set; } = string.Empty;

            [JsonPropertyName("password")]
            public string Password { get; set; } = string.Empty;

            [JsonPropertyName("returnSecureToken")]
            public bool ReturnSecureToken { get; set; }
        }

        private class FirebaseAuthResponse
        {
            [JsonPropertyName("email")]
            public string? Email { get; set; }

            [JsonPropertyName("idToken")]
            public string? IdToken { get; set; }

            [JsonPropertyName("refreshToken")]
            public string? RefreshToken { get; set; }

            [JsonPropertyName("localId")]
            public string? LocalId { get; set; }

            [JsonPropertyName("expiresIn")]
            public string? ExpiresIn { get; set; }
        }

        private class FirebaseErrorEnvelope
        {
            [JsonPropertyName("error")]
            public FirebaseErrorBody? Error { get; set; }
        }

        private class FirebaseErrorBody
        {
            [JsonPropertyName("message")]
            public string? Message { get; set; }
        }
    }
}