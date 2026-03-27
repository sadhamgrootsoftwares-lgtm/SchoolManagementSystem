using School.Application.DTOs;
using System.Net.Http.Json;

namespace School.BlazorUI.Services
{
    public class StudentService : IStudentService
    {
        private readonly HttpClient _httpClient;

        public StudentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<StudentDto>> GetStudents()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<StudentDto>>("api/students") ?? new List<StudentDto>();
        }

        public async Task<StudentDto?> GetStudent(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<StudentDto>($"api/students/{id}");
        }

        public async Task<bool> AddStudent(CreateStudentDto student)
        {
            var response = await _httpClient.PostAsJsonAsync("api/students", student);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateStudent(StudentDto student)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/students/{student.Id}", student);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteStudent(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"api/students/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
