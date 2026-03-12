using AlcoholService.Contracts.Groups;
using FluentValidation;

namespace AlcoholService.Core.Groups.Queries.GetAll
{
    public class GetAllValidator : AbstractValidator<GetAllRequest>
    {
        public GetAllValidator()
        {
            RuleFor(r => r.Page)
                .GreaterThanOrEqualTo(1).When(r => r.Page.HasValue)
                .WithMessage("Страница должна быть больше нуля!");

            RuleFor(r => r.Size)
                .GreaterThanOrEqualTo(1).When(r => r.Size.HasValue)
                .WithMessage("Размер выдачи на странице должен быть больше 0!");
        }
    }
}
