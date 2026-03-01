using AlcoholService.Contracts.Groups;
using AlcoholService.Core.Abstractions;

namespace AlcoholService.Core.Groups.Commands
{
    public record CreateGroupCommand(CreateGroupRequest Group) : ICommand;
}
