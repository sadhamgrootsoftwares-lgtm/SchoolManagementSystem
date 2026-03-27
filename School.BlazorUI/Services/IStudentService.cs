using School.Application.DTOs;

namespace School.BlazorUI.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetStudents();
        Task<StudentDto?> GetStudent(Guid id);
        Task<bool> AddStudent(CreateStudentDto student);
        Task<bool> UpdateStudent(StudentDto student);
        Task<bool> DeleteStudent(Guid id);
    }
}
