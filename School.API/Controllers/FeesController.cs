using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Application.Interfaces;
using School.Domain.Entities;
using AutoMapper;

namespace School.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FeesController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetFees()
        {
            var fees = await _unitOfWork.Fees.GetAllAsync();
            return Ok(fees);
        }

        [HttpPost("GenerateForSection/{sectionId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GenerateFeesForSection(Guid sectionId, [FromBody] decimal amount, [FromQuery] string description, [FromQuery] DateTime dueDate)
        {
            var students = await _unitOfWork.Students.FindAsync(s => s.SectionId == sectionId);
            foreach (var student in students)
            {
                await _unitOfWork.Fees.AddAsync(new Fee
                {
                    StudentId = student.Id,
                    Amount = amount,
                    Description = description,
                    DueDate = dueDate,
                    IsPaid = false
                });
            }
            await _unitOfWork.CompleteAsync();
            return Ok();
        }

        [HttpPut("{id}/Pay")]
        [Authorize(Roles = "Admin,Student")]
        public async Task<IActionResult> MarkAsPaid(Guid id)
        {
            var fee = await _unitOfWork.Fees.GetByIdAsync(id);
            if (fee == null) return NotFound();
            fee.IsPaid = true;
            _unitOfWork.Fees.Update(fee);
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }
    }
}

