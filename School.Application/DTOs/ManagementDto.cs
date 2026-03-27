using System;

namespace School.Application.DTOs
{
    public class AttendanceDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
    }

    public class CreateAttendanceDto
    {
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        public Guid StudentId { get; set; }
    }

    public class MarkDto
    {
        public Guid Id { get; set; }
        public int ObtainedMarks { get; set; }
        public int TotalMarks { get; set; }
        public Guid ExamId { get; set; }
        public string? ExamName { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
    }

    public class CreateMarkDto
    {
        public int ObtainedMarks { get; set; }
        public int TotalMarks { get; set; }
        public Guid ExamId { get; set; }
        public Guid StudentId { get; set; }
    }

    public class FeeDto
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
    }

    public class CreateFeeDto
    {
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public Guid StudentId { get; set; }
    }

    public class ExamDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public Guid SubjectId { get; set; }
        public string? SubjectName { get; set; }
    }

    public class CreateExamDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public Guid SubjectId { get; set; }
    }
}
