using FluentValidation;
using Travel.Web.DTOs.ReservationDtos;

namespace Travel.Web.Validations.ReservationValidations
{
    public class CreateReservationValidator : AbstractValidator<CreateReservationDto>
    {
        public CreateReservationValidator()
        {
            RuleFor(x => x.TourId).NotEmpty().WithMessage("Tur bilgisi eksik.");
            RuleFor(x => x.TourDateId).NotEmpty().WithMessage("Lütfen bir tur tarihi seçin.");
            RuleFor(x => x.AdultCount).GreaterThanOrEqualTo(1).WithMessage("En az 1 yetişkin seçilmelidir.");
            RuleFor(x => x.ChildCount).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Ad soyad boş bırakılamaz.");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir e-posta giriniz.");
            RuleFor(x => x.Phone).NotEmpty().WithMessage("Telefon boş bırakılamaz.");
        }
    }
}
