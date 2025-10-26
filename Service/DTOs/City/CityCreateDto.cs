using FluentValidation;

namespace Service.DTOs.City
{
    public class CityCreateDto
    {
        public string Name { get; set; }
        public int Population { get; set; }
        public int CountryId { get; set; }
    }
    public class CityCreateDtoValidator : AbstractValidator<CityCreateDto>
    {
        public CityCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Population)
                .NotNull().WithMessage("Population is required");
            RuleFor(x => x.CountryId)
               .NotNull().WithMessage("Country Id is required");
        }
    }
}
