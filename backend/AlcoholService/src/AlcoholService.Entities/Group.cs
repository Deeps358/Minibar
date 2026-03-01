using System.Runtime.InteropServices;
using AlcoholService.Entities.ValueObjects.Groups;
using CSharpFunctionalExtensions;

namespace AlcoholService.Entities
{
    public class Group
    {
        private readonly List<AlcoholGroup> _alcohols = [];

        private Group()
        {
            // efcore
        }

        private Group(
            GroupId id,
            GroupName name,
            bool isActive)
        {
            Id = id;
            Name = name;
            IsActive = isActive;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public GroupId Id { get; private set; } = null!;

        public GroupName Name { get; private set; } = null!;

        public bool IsActive { get; private set; }

        public IReadOnlyList<AlcoholGroup> Alcohols => _alcohols;

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        public static Result<Group> Create(
            GroupId id,
            GroupName name,
            bool isActive)
        {
            Group group = new Group(id, name, isActive);
            return group;
        }
    }
}