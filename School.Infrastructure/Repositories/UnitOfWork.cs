using System;
using System.Threading.Tasks;
using School.Application.Interfaces;
using School.Infrastructure.Data;

namespace School.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SchoolDbContext _context;

        public UnitOfWork(SchoolDbContext context)
        {
            _context = context;
            Students = new StudentRepository(_context);
            Teachers = new TeacherRepository(_context);
            Subjects = new SubjectRepository(_context);
            Attendances = new AttendanceRepository(_context);
            Fees = new FeeRepository(_context);
            Exams = new ExamRepository(_context);
            Marks = new MarkRepository(_context);
            Classes = new ClassRepository(_context);
            Sections = new SectionRepository(_context);
        }

        public IStudentRepository Students { get; private set; }
        public ITeacherRepository Teachers { get; private set; }
        public ISubjectRepository Subjects { get; private set; }
        public IAttendanceRepository Attendances { get; private set; }
        public IFeeRepository Fees { get; private set; }
        public IExamRepository Exams { get; private set; }
        public IMarkRepository Marks { get; private set; }
        public IClassRepository Classes { get; private set; }
        public ISectionRepository Sections { get; private set; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
