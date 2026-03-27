using System;
using System.Collections.Generic;

namespace School.Domain.Entities
{
    public class Subject
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        
        public Guid? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }

    public class Attendance
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        
        public Guid? SectionId { get; set; }
        public Section? Section { get; set; }
    }

    public class Fee
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
        public string Description { get; set; } = string.Empty;
        
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
    }

    public class Exam
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
        
        public ICollection<Mark> Marks { get; set; } = new List<Mark>();
    }

    public class Mark
    {
        public Guid Id { get; set; }
        public int ObtainedMarks { get; set; }
        public int TotalMarks { get; set; }
        
        public Guid ExamId { get; set; }
        public Exam Exam { get; set; } = null!;
        
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
    }
}
