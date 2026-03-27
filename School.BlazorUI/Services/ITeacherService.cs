using School.Application.DTOs;

namespace School.BlazorUI.Services
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetTeachers();
        Task<TeacherDto?> GetTeacher(Guid id);
        Task<bool> AddTeacher(TeacherDto teacher);
        Task<bool> UpdateTeacher(TeacherDto teacher);
        Task<bool> DeleteTeacher(Guid id);
    }
}
