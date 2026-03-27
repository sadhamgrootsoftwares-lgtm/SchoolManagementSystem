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
    public class SubjectsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SubjectsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetSubjects()
        {
            var subjects = await _unitOfWork.Subjects.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<SubjectDto>>(subjects));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubject(Guid id)
        {
            var subject = await _unitOfWork.Subjects.GetByIdAsync(id);
            if (subject == null) return NotFound();
            return Ok(_mapper.Map<SubjectDto>(subject));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectDto createSubjectDto)
        {
            var subject = _mapper.Map<Subject>(createSubjectDto);
            await _unitOfWork.Subjects.AddAsync(subject);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetSubject), new { id = subject.Id }, _mapper.Map<SubjectDto>(subject));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSubject(Guid id, [FromBody] SubjectDto subjectDto)
        {
            if (id != subjectDto.Id) return BadRequest();
            var subject = _mapper.Map<Subject>(subjectDto);
            _unitOfWork.Subjects.Update(subject);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSubject(Guid id)
        {
            var subject = await _unitOfWork.Subjects.GetByIdAsync(id);
            if (subject == null) return NotFound();
            _unitOfWork.Subjects.Remove(subject);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }
    }
}

