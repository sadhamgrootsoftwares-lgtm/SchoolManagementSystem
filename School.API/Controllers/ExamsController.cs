using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Application.Interfaces;
using School.Domain.Entities;
using AutoMapper;

using School.Application.DTOs;

namespace School.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExamsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ExamsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetExams()
        {
            var exams = await _unitOfWork.Exams.GetAllAsync(e => e.Subject);
            return Ok(_mapper.Map<IEnumerable<ExamDto>>(exams));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> CreateExam([FromBody] CreateExamDto createExamDto)
        {
            var exam = _mapper.Map<Exam>(createExamDto);
            await _unitOfWork.Exams.AddAsync(exam);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetExams), new { id = exam.Id }, _mapper.Map<ExamDto>(exam));
        }
    }
}
