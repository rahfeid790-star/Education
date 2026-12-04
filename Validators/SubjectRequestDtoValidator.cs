using Education.Models.DTOs;
using FluentValidation;

namespace Education.Validators
{
    public class SubjectRequestDtoValidator : AbstractValidator<SubjectRequestDto>
    {
        public SubjectRequestDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Subject title is required.")
                .MinimumLength(3).WithMessage("Subject title must be at least 3 characters.")
                .MaximumLength(100).WithMessage("Subject title cannot exceed 100 characters.");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Subject code is required.")
                .MinimumLength(2).WithMessage("Subject code must be at least 2 characters.")
                .MaximumLength(20).WithMessage("Subject code cannot exceed 20 characters.");

            RuleFor(x => x.CreditHours)
                .InclusiveBetween(1, 10).WithMessage("Credit hours must be between 1 and 10.");

            RuleFor(x => x.TeacherId)
                .GreaterThan(0).WithMessage("Valid Teacher ID is required.");
        }
    }
}