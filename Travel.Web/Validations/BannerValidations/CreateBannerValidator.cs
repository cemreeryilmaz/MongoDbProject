using FluentValidation;
using Travel.Web.DTOs.BannerDtos;

namespace Travel.Web.Validations.BannerValidations
{
    public class CreateBannerValidator : AbstractValidator<CreateBannerDto>
    {
        public CreateBannerValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık alanı boş bırakılamaz.").MinimumLength(3).WithMessage("Başlık en az 3 karakter olmalıdır.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama alanı boş bırakılamaz.").MaximumLength(250).WithMessage("Açıklama alanı en fazla 250 karakter olabilir.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Resim URL'si alanı boş bırakılamaz.");
        }
    }
}
