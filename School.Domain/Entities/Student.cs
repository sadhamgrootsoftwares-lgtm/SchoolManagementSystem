using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Entities
{
    public class Student
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string RegistrationNumber { get; set; } = string.Empty;

        public Guid? SectionId { get; set; }
        public Section? Section { get; set; }
        
        public ICollection<Mark> Marks { get; set; } = new List<Mark>();
        public ICollection<Fee> Fees { get; set; } = new List<Fee>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
