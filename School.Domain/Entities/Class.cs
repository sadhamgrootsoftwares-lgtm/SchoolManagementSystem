using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Entities
{
    public class Class
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        public ICollection<Section> Sections { get; set; } = new List<Section>();
    }
}
