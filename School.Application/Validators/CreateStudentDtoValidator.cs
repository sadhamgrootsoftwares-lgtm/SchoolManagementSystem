using FluentValidation;
using School.Application.DTOs;

namespace School.Application.Validators
{
    public class CreateStudentDtoValidator : AbstractValidator<CreateStudentDto>
    {
        public CreateStudentDtoValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.RegistrationNumber).NotEmpty().MaximumLength(20);
            RuleFor(x => x.DateOfBirth).NotEmpty().LessThan(DateTime.Now);
        }
    }
}
