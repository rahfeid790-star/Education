using Education.Models.DTOs;
using FluentValidation;

namespace Education.Validators
{
    public class TeacherRequestDtoValidator : AbstractValidator<TeacherRequestDto>
    {
        public TeacherRequestDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Teacher name is required.")
                .MinimumLength(3).WithMessage("Teacher name must be at least 3 characters.")
                .MaximumLength(100).WithMessage("Teacher name cannot exceed 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(x => x.Salary)
                .GreaterThan(0).WithMessage("Salary must be greater than zero.");

            RuleFor(x => x.SchoolId)
                .GreaterThan(0).WithMessage("Valid School ID is required.");
        }
    }
}