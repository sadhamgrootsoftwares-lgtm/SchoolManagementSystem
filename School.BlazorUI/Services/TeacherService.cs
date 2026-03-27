using School.Application.DTOs;
using System.Net.Http.Json;

namespace School.BlazorUI.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly HttpClient _httpClient;

        public TeacherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<TeacherDto>> GetTeachers()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<TeacherDto>>("api/Teachers") ?? new List<TeacherDto>();
        }

        public async Task<TeacherDto?> GetTeacher(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<TeacherDto>($"api/Teachers/{id}");
        }

        public async Task<bool> AddTeacher(TeacherDto teacher)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Teachers", teacher);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateTeacher(TeacherDto teacher)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Teachers/{teacher.Id}", teacher);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTeacher(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"api/Teachers/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
