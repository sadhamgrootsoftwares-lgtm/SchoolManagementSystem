using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Application.Interfaces;
using School.Domain.Entities;
using AutoMapper;

namespace School.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ClassesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClassesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetClasses()
        {
            var classes = await _unitOfWork.Classes.GetAllAsync();
            return Ok(classes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateClass([FromBody] Class academicClass)
        {
            if (academicClass.Id == Guid.Empty)
            {
                academicClass.Id = Guid.NewGuid();
            }
            await _unitOfWork.Classes.AddAsync(academicClass);
            await _unitOfWork.CompleteAsync();
            return Ok(academicClass);
        }

        [HttpGet("Sections")]
        public async Task<IActionResult> GetSections()
        {
            var sections = await _unitOfWork.Sections.GetAllAsync();
            return Ok(sections);
        }

        [HttpPost("Sections")]
        public async Task<IActionResult> CreateSection([FromBody] Section section)
        {
            if (section.Id == Guid.Empty)
            {
                section.Id = Guid.NewGuid();
            }
            await _unitOfWork.Sections.AddAsync(section);
            await _unitOfWork.CompleteAsync();
            return Ok(section);
        }

        [HttpGet("{classId}/Sections")]
        public async Task<IActionResult> GetSectionsByClass(Guid classId)
        {
            var sections = await _unitOfWork.Sections.FindAsync(s => s.ClassId == classId);
            return Ok(sections);
        }
    }
}
