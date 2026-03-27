using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Application.DTOs;
using School.Application.Interfaces;
using School.Domain.Entities;
using AutoMapper;

namespace School.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TeachersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TeachersController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetTeachers()
        {
            var teachers = await _unitOfWork.Teachers.GetAllAsync(t => t.Subjects);
            return Ok(_mapper.Map<IEnumerable<TeacherDto>>(teachers));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeacher(Guid id)
        {
            var teachers = await _unitOfWork.Teachers.FindAsync(t => t.Id == id, t => t.Subjects);
            var teacher = teachers.FirstOrDefault();
            if (teacher == null) return NotFound();
            return Ok(_mapper.Map<TeacherDto>(teacher));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTeacher([FromBody] CreateTeacherDto createTeacherDto)
        {
            var teacher = _mapper.Map<Teacher>(createTeacherDto);
            await _unitOfWork.Teachers.AddAsync(teacher);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetTeacher), new { id = teacher.Id }, _mapper.Map<TeacherDto>(teacher));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTeacher(Guid id, [FromBody] TeacherDto teacherDto)
        {
            if (id != teacherDto.Id) return BadRequest();
            var teacher = _mapper.Map<Teacher>(teacherDto);
            _unitOfWork.Teachers.Update(teacher);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTeacher(Guid id)
        {
            var teacher = await _unitOfWork.Teachers.GetByIdAsync(id);
            if (teacher == null) return NotFound();
            _unitOfWork.Teachers.Remove(teacher);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }
    }
}
