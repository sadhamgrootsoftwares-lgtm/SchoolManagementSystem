using System.ComponentModel.DataAnnotations;

namespace School.Application.DTOs
{
    public class SubjectDto
    {
        public Guid Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string Code { get; set; } = string.Empty;
        
        public Guid? TeacherId { get; set; }
        public string? TeacherName { get; set; }
    }

    public class CreateSubjectDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string Code { get; set; } = string.Empty;
        
        public Guid? TeacherId { get; set; }
    }
}
