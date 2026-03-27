using School.Application.Interfaces;
using School.Domain.Entities;
using School.Infrastructure.Data;

namespace School.Infrastructure.Repositories
{
    public class SubjectRepository : GenericRepository<Subject>, ISubjectRepository
    {
        public SubjectRepository(SchoolDbContext context) : base(context) { }
    }

    public class AttendanceRepository : GenericRepository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(SchoolDbContext context) : base(context) { }
    }

    public class FeeRepository : GenericRepository<Fee>, IFeeRepository
    {
        public FeeRepository(SchoolDbContext context) : base(context) { }
    }

    public class ExamRepository : GenericRepository<Exam>, IExamRepository
    {
        public ExamRepository(SchoolDbContext context) : base(context) { }
    }

    public class MarkRepository : GenericRepository<Mark>, IMarkRepository
    {
        public MarkRepository(SchoolDbContext context) : base(context) { }
    }

    public class ClassRepository : GenericRepository<Class>, IClassRepository
    {
        public ClassRepository(SchoolDbContext context) : base(context) { }
    }

    public class SectionRepository : GenericRepository<Section>, ISectionRepository
    {
        public SectionRepository(SchoolDbContext context) : base(context) { }
    }
}
