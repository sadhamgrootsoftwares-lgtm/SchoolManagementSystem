using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Entities
{
    public class Section
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        
        public Guid ClassId { get; set; }
        public Class Class { get; set; } = null!;
        
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
