using Education.Models.DTOs;
using FluentValidation;

namespace Education.Validators
{
    public class SchoolRequestDtoValidator : AbstractValidator<SchoolRequestDto>
    {
        public SchoolRequestDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("School name is required.")
                .MaximumLength(100).WithMessage("School name cannot exceed 100 characters.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.");
        }
    }
}