using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Groups;
using CSharpFunctionalExtensions;
using Shared.Kernel;

namespace AlcoholService.Core.Groups
{
    public interface IGroupsRepository
    {
        Task<Result<Guid, Error>> CreateAsync(Group group, CancellationToken cancellationToken);

        Task<Result<Group[], Error>> GetByIdsAsync(GroupId[] ids, CancellationToken cancellationToken);
    }
}
