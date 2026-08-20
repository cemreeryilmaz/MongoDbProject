using FluentValidation;
using Travel.Web.DTOs.QuestionDtos;

namespace Travel.Web.Validations.QuestionValidations
{
    public class CreateQuestionValidator : AbstractValidator<CreateQuestionDto>
    {
        public CreateQuestionValidator()
        {
            RuleFor(x => x.TourId).NotEmpty();
            RuleFor(x => x.QuestionText)
                .NotEmpty().WithMessage("Soru boş bırakılamaz.")
                .MinimumLength(5).WithMessage("Soru en az 5 karakter olmalıdır.");
        }
    }
}
