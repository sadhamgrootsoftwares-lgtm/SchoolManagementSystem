using School.Domain.Entities;

namespace School.Application.Interfaces
{
    public interface ISubjectRepository : IGenericRepository<Subject> { }
    public interface IAttendanceRepository : IGenericRepository<Attendance> { }
    public interface IFeeRepository : IGenericRepository<Fee> { }
    public interface IExamRepository : IGenericRepository<Exam> { }
    public interface IMarkRepository : IGenericRepository<Mark> { }
    public interface IClassRepository : IGenericRepository<Class> { }
    public interface ISectionRepository : IGenericRepository<Section> { }
}
