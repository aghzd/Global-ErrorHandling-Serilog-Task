using FluentValidation;

namespace Service.DTOs.Country
{
    public class CountryCreateDto
    {
        public string Name { get; set; }
        public int Population { get; set; }
    }
    public class CountryCreateDtoValidator : AbstractValidator<CountryCreateDto>
    {
        public CountryCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Population)
                .NotNull().WithMessage("Population is required");
        }
    }
}
