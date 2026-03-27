using System;
using System.Threading.Tasks;

namespace School.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }
        ITeacherRepository Teachers { get; }
        ISubjectRepository Subjects { get; }
        IAttendanceRepository Attendances { get; }
        IFeeRepository Fees { get; }
        IExamRepository Exams { get; }
        IMarkRepository Marks { get; }
        IClassRepository Classes { get; }
        ISectionRepository Sections { get; }
        
        Task<int> CompleteAsync();
    }
}
