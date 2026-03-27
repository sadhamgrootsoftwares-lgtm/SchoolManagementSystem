using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using School.Application.DTOs;
using School.Application.Interfaces;
using School.Domain.Entities;

namespace School.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            var students = await _unitOfWork.Students.GetAllAsync(s => s.Section!, s => s.Section!.Class!);
            return Ok(_mapper.Map<IEnumerable<StudentDto>>(students));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(Guid id)
        {
            var students = await _unitOfWork.Students.FindAsync(s => s.Id == id, s => s.Section!, s => s.Section!.Class!);
            var student = students.FirstOrDefault();

            if (student == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<StudentDto>(student));
        }

        [HttpPost]
        public async Task<ActionResult<StudentDto>> PostStudent(CreateStudentDto createStudentDto)
        {
            var student = _mapper.Map<Student>(createStudentDto);
            student.Id = Guid.NewGuid();

            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.CompleteAsync();

            var studentDto = _mapper.Map<StudentDto>(student);

            return CreatedAtAction("GetStudent", new { id = student.Id }, studentDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(Guid id, StudentDto studentDto)
        {
            if (id != studentDto.Id)
            {
                return BadRequest();
            }

            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            _mapper.Map(studentDto, student);
            
            _unitOfWork.Students.Update(student);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            _unitOfWork.Students.Remove(student);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}
