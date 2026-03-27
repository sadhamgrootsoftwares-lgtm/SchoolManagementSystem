using AutoMapper;
using School.Application.DTOs;
using School.Domain.Entities;

namespace School.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentDto>()
                .ForMember(d => d.SectionName, o => o.MapFrom(s => s.Section != null ? s.Section.Name : null))
                .ForMember(d => d.ClassName, o => o.MapFrom(s => s.Section != null && s.Section.Class != null ? s.Section.Class.Name : null))
                .ReverseMap();
            CreateMap<CreateStudentDto, Student>();

            CreateMap<Teacher, TeacherDto>()
                .ForMember(d => d.SubjectNames, o => o.MapFrom(s => s.Subjects.Select(sb => sb.Name).ToList()))
                .ReverseMap();
            CreateMap<CreateTeacherDto, Teacher>();

            CreateMap<Subject, SubjectDto>().ReverseMap();
            CreateMap<CreateSubjectDto, Subject>();

            CreateMap<Attendance, AttendanceDto>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}"))
                .ReverseMap();
            CreateMap<CreateAttendanceDto, Attendance>();

            CreateMap<Mark, MarkDto>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}"))
                .ForMember(d => d.ExamName, o => o.MapFrom(s => s.Exam.Name))
                .ReverseMap();
            CreateMap<CreateMarkDto, Mark>();

            CreateMap<Fee, FeeDto>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}"))
                .ReverseMap();
            CreateMap<CreateFeeDto, Fee>();

            CreateMap<Exam, ExamDto>()
                .ForMember(d => d.SubjectName, o => o.MapFrom(s => s.Subject.Name))
                .ReverseMap();
            CreateMap<CreateExamDto, Exam>();
            
            // Add other mappings here as we create more DTOs
        }
    }
}
