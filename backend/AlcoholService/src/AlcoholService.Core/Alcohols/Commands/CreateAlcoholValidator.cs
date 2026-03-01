using AlcoholService.Contracts.Alcohols;
using AlcoholService.Entities;
using FluentValidation;

namespace AlcoholService.Core.Alcohols.Commands
{
    public class CreateAlcoholValidator : AbstractValidator<CreateAlcoholRequest>
    {
        public CreateAlcoholValidator()
        {
            RuleFor(a => a.Name)
                .NotEmpty().WithMessage("Имя не может быть пустым!")
                .MinimumLength(LengthConsts.LENGTH_3).WithMessage("Имя не может быть меньше 3 символов!")
                .MaximumLength(LengthConsts.LENGTH_100).WithMessage("Имя не может быть больше 100 символов!");

            RuleFor(a => a.GroupsIds)
                .NotEmpty().WithMessage("Должна быть указана хотя бы одна группа!");
        }
    }
}