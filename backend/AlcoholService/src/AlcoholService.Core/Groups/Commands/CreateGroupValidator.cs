using AlcoholService.Contracts.Groups;
using AlcoholService.Entities;
using FluentValidation;

namespace AlcoholService.Core.Groups.Commands
{
    public class CreateGroupValidator : AbstractValidator<CreateGroupRequest>
    {
        public CreateGroupValidator()
        {
            RuleFor(g => g.NameRus)
                .NotEmpty().WithMessage("Имя  не может быть пустым!")
                .MinimumLength(LengthConsts.LENGTH_3).WithMessage("Имя группы(рус) не может быть меньше 3 символов!")
                .MaximumLength(LengthConsts.LENGTH_50).WithMessage("Имя группы(рус) не может быть больше 50 символов!");

            RuleFor(g => g.NameEng)
                .NotEmpty().WithMessage("Имя группы(енг) не может быть пустым!")
                .MinimumLength(LengthConsts.LENGTH_3).WithMessage("Имя группы(енг) не может быть меньше 3 символов!")
                .MaximumLength(LengthConsts.LENGTH_50).WithMessage("Имя группы(енг) не может быть больше 50 символов!");
        }
    }
}
