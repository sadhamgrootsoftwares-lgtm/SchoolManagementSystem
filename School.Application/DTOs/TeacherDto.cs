using System.ComponentModel.DataAnnotations;

namespace School.Application.DTOs
{
    public class TeacherDto
    {
        public Guid Id { get; set; }
        
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public string Subject { get; set; } = string.Empty;
        public List<string> SubjectNames { get; set; } = new List<string>();
    }

    public class CreateTeacherDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public string Subject { get; set; } = string.Empty;
    }
}
