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
    public class ManagementController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ManagementController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Attendance
        [HttpPost("Attendance")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> MarkAttendance([FromBody] IEnumerable<CreateAttendanceDto> attendanceDtos)
        {
            var attendances = _mapper.Map<IEnumerable<Attendance>>(attendanceDtos);
            foreach (var attendance in attendances)
            {
                await _unitOfWork.Attendances.AddAsync(attendance);
            }
            await _unitOfWork.CompleteAsync();
            return Ok();
        }

        [HttpGet("Attendance/Student/{studentId}")]
        public async Task<IActionResult> GetStudentAttendance(Guid studentId)
        {
            var attendances = await _unitOfWork.Attendances.FindAsync(a => a.StudentId == studentId, a => a.Student);
            var dtos = _mapper.Map<IEnumerable<AttendanceDto>>(attendances);
            return Ok(dtos);
        }

        // Marks
        [HttpPost("Marks")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> EnterMarks([FromBody] IEnumerable<CreateMarkDto> markDtos)
        {
            var marks = _mapper.Map<IEnumerable<Mark>>(markDtos);
            foreach (var mark in marks)
            {
                await _unitOfWork.Marks.AddAsync(mark);
            }
            await _unitOfWork.CompleteAsync();
            return Ok();
        }

        [HttpGet("Marks/Student/{studentId}")]
        public async Task<IActionResult> GetStudentMarks(Guid studentId)
        {
            var marks = await _unitOfWork.Marks.FindAsync(m => m.StudentId == studentId, m => m.Student, m => m.Exam);
            var dtos = _mapper.Map<IEnumerable<MarkDto>>(marks);
            return Ok(dtos);
        }

        // Fees
        [HttpPost("Fees")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GenerateFee([FromBody] CreateFeeDto feeDto)
        {
            var fee = _mapper.Map<Fee>(feeDto);
            await _unitOfWork.Fees.AddAsync(fee);
            await _unitOfWork.CompleteAsync();
            return Ok(fee);
        }

        [HttpGet("Fees/Student/{studentId}")]
        public async Task<IActionResult> GetStudentFees(Guid studentId)
        {
            var fees = await _unitOfWork.Fees.FindAsync(f => f.StudentId == studentId, f => f.Student);
            var dtos = _mapper.Map<IEnumerable<FeeDto>>(fees);
            return Ok(dtos);
        }
    }
}

