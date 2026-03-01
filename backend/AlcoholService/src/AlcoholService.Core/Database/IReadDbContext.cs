using AlcoholService.Entities;

namespace AlcoholService.Core.Database
{
    public interface IReadDbContext
    {
        IQueryable<Alcohol> AlcoholsRead { get; }

        IQueryable<Group> GroupsRead { get; }

        IQueryable<AlcoholGroup> AlcoholGroupsRead { get; }
    }
}