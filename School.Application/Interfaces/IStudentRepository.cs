using System;
using System.Threading.Tasks;
using School.Domain.Entities;

namespace School.Application.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        // Add student specific methods if needed
    }
}
