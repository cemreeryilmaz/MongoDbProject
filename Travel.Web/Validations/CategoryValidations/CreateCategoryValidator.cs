using FluentValidation;
using Travel.Web.DTOs.CategoryDtos;
using Travel.Web.DTOs.DestinationDtos;

namespace Travel.Web.Validations.CategoryValidations
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.NameTr).NotEmpty().WithMessage("Kategori adı (TR) boş bırakılamaz.");
        }
    }

    public class CreateDestinationValidator : AbstractValidator<CreateDestinationDto>
    {
        public CreateDestinationValidator()
        {
            RuleFor(x => x.Country).NotEmpty().WithMessage("Ülke boş bırakılamaz.");
            RuleFor(x => x.City).NotEmpty().WithMessage("Şehir boş bırakılamaz.");
        }
    }
}
