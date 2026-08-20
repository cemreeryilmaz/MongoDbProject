using FluentValidation;
using Travel.Web.DTOs.CommentDtos;

namespace Travel.Web.Validations.CommentValidations
{
    public class CreateCommentValidator : AbstractValidator<CreateCommentDto>
    {
        public CreateCommentValidator()
        {
            RuleFor(x => x.TourId).NotEmpty();
            RuleFor(x => x.Rating).InclusiveBetween(1, 5).WithMessage("Puan 1 ile 5 arasında olmalıdır.");
            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Yorum boş bırakılamaz.")
                .MinimumLength(5).WithMessage("Yorum en az 5 karakter olmalıdır.");
        }
    }
}
