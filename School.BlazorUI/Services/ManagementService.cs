using School.Application.DTOs;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace School.BlazorUI.Services
{
    public interface IManagementService
    {
        // Attendance
        Task<bool> MarkAttendance(IEnumerable<CreateAttendanceDto> attendances);
        Task<IEnumerable<AttendanceDto>> GetStudentAttendance(Guid studentId);
        
        // Marks
        Task<bool> EnterMarks(IEnumerable<CreateMarkDto> marks);
        Task<IEnumerable<MarkDto>> GetStudentMarks(Guid studentId);
        
        // Fees
        Task<bool> GenerateFee(CreateFeeDto fee);
        Task<IEnumerable<FeeDto>> GetStudentFees(Guid studentId);
    }

    public class ManagementService : IManagementService
    {
        private readonly HttpClient _httpClient;

        public ManagementService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> MarkAttendance(IEnumerable<CreateAttendanceDto> attendances)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Management/Attendance", attendances);
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<AttendanceDto>> GetStudentAttendance(Guid studentId)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<AttendanceDto>>($"api/Management/Attendance/Student/{studentId}") ?? new List<AttendanceDto>();
        }

        public async Task<bool> EnterMarks(IEnumerable<CreateMarkDto> marks)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Management/Marks", marks);
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<MarkDto>> GetStudentMarks(Guid studentId)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<MarkDto>>($"api/Management/Marks/Student/{studentId}") ?? new List<MarkDto>();
        }

        public async Task<bool> GenerateFee(CreateFeeDto fee)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Management/Fees", fee);
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<FeeDto>> GetStudentFees(Guid studentId)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<FeeDto>>($"api/Management/Fees/Student/{studentId}") ?? new List<FeeDto>();
        }
    }
}
