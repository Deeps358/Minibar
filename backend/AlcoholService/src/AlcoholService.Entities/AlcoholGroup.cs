using AlcoholService.Entities.ValueObjects.Alcohols;
using AlcoholService.Entities.ValueObjects.Groups;
using CSharpFunctionalExtensions;

namespace AlcoholService.Entities
{
    public class AlcoholGroup
    {
        public AlcoholGroup()
        {
            // ef
        }

        public AlcoholGroup(AlcoId alcoId, GroupId groupId)
        {
            GroupId = groupId;
            AlcoId = alcoId;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public AlcoId AlcoId { get; private set; } = null!;

        public GroupId GroupId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        public static Result<AlcoholGroup> Create(
            AlcoId alcoId,
            GroupId groupId)
        {
            AlcoholGroup alcoholGroups = new AlcoholGroup(alcoId, groupId);
            return alcoholGroups;
        }
    }
}