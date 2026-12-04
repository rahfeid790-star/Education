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
        .MinimumLength(3).WithMessage("School name must be at least 3 characters.")
        .MaximumLength(100).WithMessage("School name cannot exceed 100 characters.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MinimumLength(5).WithMessage("Address must be at least 5  characters.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone is required.")
                .Matches(@"^(010|011|012|015)\d{8}$")
        .WithMessage("Phone must be a valid 11-digit Egyptian mobile number (010, 011, 012, 015).");
        }
    }
}