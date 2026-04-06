using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using SmartTasks.Interfaces;
using SmartTasks.Models;

namespace SmartTasks.Services
{
    public class FirestoreTaskSyncService : ICloudTaskSyncService
    {
        private const string FirestoreProjectId = "cmd-jy";
        private const string BaseUrl = "https://firestore.googleapis.com/v1";

        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public FirestoreTaskSyncService(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public async Task<(bool Success, string Message)> UploadAllTasksAsync(IEnumerable<TaskItem> tasks)
        {
            if (!TryGetAuthValues(out var userId, out var idToken, out var authError))
            {
                return (false, authError);
            }

            try
            {
                foreach (var task in tasks)
                {
                    var request = new HttpRequestMessage(HttpMethod.Patch, BuildDocumentUrl(userId!, task.Id));
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", idToken);

                    var payload = new
                    {
                        fields = new
                        {
                            id = new { integerValue = task.Id.ToString() },
                            title = new { stringValue = task.Title ?? string.Empty },
                            description = new { stringValue = task.Description ?? string.Empty },
                            isCompleted = new { booleanValue = task.IsCompleted },
                            createdAt = new { timestampValue = task.CreatedAt.ToUniversalTime().ToString("O") }
                        }
                    };

                    request.Content = JsonContent.Create(payload);

                    var response = await _httpClient.SendAsync(request);

                    if (!response.IsSuccessStatusCode)
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        return (false, $"Cloud upload failed: {response.StatusCode} - {body}");
                    }
                }

                return (true, "All local tasks uploaded to Firestore.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message, List<TaskItem> Tasks)> DownloadAllTasksAsync()
        {
            if (!TryGetAuthValues(out var userId, out var idToken, out var authError))
            {
                return (false, authError, new List<TaskItem>());
            }

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, BuildCollectionUrl(userId!));
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", idToken);

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    return (false, $"Cloud download failed: {response.StatusCode} - {body}", new List<TaskItem>());
                }

                var result = await response.Content.ReadFromJsonAsync<FirestoreListResponse>();

                var tasks = new List<TaskItem>();

                if (result?.Documents is not null)
                {
                    foreach (var document in result.Documents)
                    {
                        if (document.Fields is null)
                            continue;

                        tasks.Add(new TaskItem
                        {
                            Id = ReadInt(document.Fields, "id"),
                            Title = ReadString(document.Fields, "title"),
                            Description = ReadString(document.Fields, "description"),
                            IsCompleted = ReadBool(document.Fields, "isCompleted"),
                            CreatedAt = ReadDateTime(document.Fields, "createdAt")
                        });
                    }
                }

                return (true, "Tasks downloaded from Firestore.", tasks);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<TaskItem>());
            }
        }

        private static string ReadString(Dictionary<string, FirestoreValue> fields, string key)
        {
            return fields.TryGetValue(key, out var value)
                ? value.StringValue ?? string.Empty
                : string.Empty;
        }

        private static int ReadInt(Dictionary<string, FirestoreValue> fields, string key)
        {
            if (fields.TryGetValue(key, out var value) &&
                int.TryParse(value.IntegerValue, out var number))
            {
                return number;
            }

            return 0;
        }

        private static bool ReadBool(Dictionary<string, FirestoreValue> fields, string key)
        {
            return fields.TryGetValue(key, out var value) && value.BooleanValue == true;
        }

        private static DateTime ReadDateTime(Dictionary<string, FirestoreValue> fields, string key)
        {
            if (fields.TryGetValue(key, out var value) &&
                DateTime.TryParse(value.TimestampValue, out var date))
            {
                return date.ToLocalTime();
            }

            return DateTime.Now;
        }

        private bool TryGetAuthValues(out string? userId, out string? idToken, out string error)
        {
            userId = _authService.CurrentUserId;
            idToken = _authService.CurrentIdToken;

            if (!_authService.IsSignedIn ||
                string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(idToken))
            {
                error = "Please sign in first.";
                return false;
            }

            if (FirestoreProjectId == "PASTE_YOUR_FIREBASE_PROJECT_ID")
            {
                error = "Please set your Firebase project ID first.";
                return false;
            }

            error = string.Empty;
            return true;
        }

        private static string BuildCollectionUrl(string userId)
        {
            return $"{BaseUrl}/projects/{FirestoreProjectId}/databases/(default)/documents/users/{userId}/tasks";
        }

        private static string BuildDocumentUrl(string userId, int taskId)
        {
            return $"{BaseUrl}/projects/{FirestoreProjectId}/databases/(default)/documents/users/{userId}/tasks/{taskId}";
        }

        private class FirestoreListResponse
        {
            [JsonPropertyName("documents")]
            public List<FirestoreDocument>? Documents { get; set; }
        }

        private class FirestoreDocument
        {
            [JsonPropertyName("fields")]
            public Dictionary<string, FirestoreValue>? Fields { get; set; }
        }

        private class FirestoreValue
        {
            [JsonPropertyName("stringValue")]
            public string? StringValue { get; set; }

            [JsonPropertyName("integerValue")]
            public string? IntegerValue { get; set; }

            [JsonPropertyName("booleanValue")]
            public bool? BooleanValue { get; set; }

            [JsonPropertyName("timestampValue")]
            public string? TimestampValue { get; set; }
        }
    }
}