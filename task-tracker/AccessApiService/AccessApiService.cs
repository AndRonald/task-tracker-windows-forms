using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;
using LoginRequest = task_tracker.Entities.LoginRequest;
using TaskEntity = task_tracker.Entities.Task;
using User = task_tracker.Entities.User;


namespace task_tracker.AccessApiService
{
    public class AccessApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string? _baseUrl = "https://localhost:7212/";

        public AccessApiService(HttpClient client)
        {
            _httpClient = client;
        }

        //public string GetBaseUrl() => $"{_baseUrl}";

        public string GetItemUrl(int id) => $"{_baseUrl}Tasks/{id}";

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}User");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<IEnumerable<User>>() ?? new List<User>();
        }

        public async Task<List<TaskEntity>> GetAllTasks() 
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}Tasks");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<TaskEntity>>() ?? new List<TaskEntity>();
        }

        public async Task<TaskEntity> CreateTask(TaskEntity task) 
        {

            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}Tasks", task);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Entities.Task>();
        }

        public async Task UpdateTask(int id, TaskEntity task) 
        {  
            var response = await _httpClient.PutAsJsonAsync(GetItemUrl(id), task);
            response.EnsureSuccessStatusCode();
        }

        public async Task<TaskEntity> GetTaskById(int id) 
        {
            var response = await _httpClient.GetAsync(GetItemUrl(id));
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Entities.Task>() ?? new Entities.Task();
        }

        public async Task DeleteTask(int id) 
        {
            var response = await _httpClient.DeleteAsync(GetItemUrl(id));
            response.EnsureSuccessStatusCode();
        }

        public async Task<User> Auth(LoginRequest user)
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}User/Auth", user);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return await response.Content.ReadFromJsonAsync<User>();
            }
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return await response.Content.ReadFromJsonAsync<User>();
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<User>();
        }
    }
}
