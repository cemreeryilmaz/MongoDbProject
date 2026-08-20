using FluentValidation;
using Travel.Web.DTOs.TourDtos;

namespace Travel.Web.Validations.TourValidations
{
    public class CreateTourValidator : AbstractValidator<CreateTourDto>
    {
        public CreateTourValidator()
        {
            RuleFor(x => x.TitleTr)
                .NotEmpty().WithMessage("Tur adı (TR) boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Tur adı en az 3 karakter olmalıdır.");
            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Kategori seçilmelidir.");
            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Destinasyon (ülke) seçilmelidir.");
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Kişi başı fiyat 0'dan büyük olmalıdır.");
            RuleFor(x => x.DurationDays)
                .GreaterThan(0).WithMessage("Tur süresi (gün) girilmelidir.");
            RuleFor(x => x.Dates)
                .Must(d => d != null && d.Any(x => x.StartDate.HasValue))
                .WithMessage("En az bir tur tarihi eklenmelidir.");
        }
    }

    public class UpdateTourValidator : AbstractValidator<UpdateTourDto>
    {
        public UpdateTourValidator()
        {
            Include(new CreateTourValidator());
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
