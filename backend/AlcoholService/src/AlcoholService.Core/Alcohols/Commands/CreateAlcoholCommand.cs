using AlcoholService.Contracts.Alcohols;
using AlcoholService.Core.Abstractions;

namespace AlcoholService.Core.Alcohols.Commands
{
    public record CreateAlcoholCommand(CreateAlcoholRequest Alcohol) : ICommand;
}