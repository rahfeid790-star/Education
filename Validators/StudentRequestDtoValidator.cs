using Education.Models.DTOs;
using FluentValidation;

namespace Education.Validators
{
    public class StudentRequestDtoValidator : AbstractValidator<StudentRequestDto>
    {
        public StudentRequestDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Student name is required.")
                .MinimumLength(3).WithMessage("Student name must be at least 3 characters.")
                .MaximumLength(100).WithMessage("Student name cannot exceed 100 characters.");

            RuleFor(x => x.Age)
                .InclusiveBetween(5, 100).WithMessage("Age must be between 5 and 100 years.");

            RuleFor(x => x.Grade)
                .NotEmpty().WithMessage("Grade is required.")
                .MinimumLength(2).WithMessage("Grade must be at least 2 characters.");

            RuleFor(x => x.SchoolId)
                .GreaterThan(0).WithMessage("Valid School ID is required.");
        }
    }
}