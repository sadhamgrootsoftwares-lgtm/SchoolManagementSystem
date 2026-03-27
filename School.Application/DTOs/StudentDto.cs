using System.ComponentModel.DataAnnotations;

namespace School.Application.DTOs
{
    public class StudentDto
    {
        public Guid Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        public DateTime DateOfBirth { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string RegistrationNumber { get; set; } = string.Empty;

        public Guid? SectionId { get; set; }
        public string? SectionName { get; set; }
        public string? ClassName { get; set; }
    }

    public class CreateStudentDto
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        public DateTime DateOfBirth { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string RegistrationNumber { get; set; } = string.Empty;

        public Guid? SectionId { get; set; }
    }
}
