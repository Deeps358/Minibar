using AlcoholService.Entities.ValueObjects.Groups;
using CSharpFunctionalExtensions;

namespace AlcoholService.Entities
{
    public class Group
    {
        private readonly List<AlcoholGroup> _alcohols = [];

        private readonly List<Group> _childrens = [];

        private Group()
        {
            // efcore
        }

        private Group(
            GroupId id,
            GroupName name,
            GroupPath path,
            Group? parent,
            bool isActive)
        {
            Id = id;
            Name = name;
            Path = path;
            Parent = parent;
            IsActive = isActive;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public GroupId Id { get; private set; } = null!;

        public GroupName Name { get; private set; } = default!;

        public GroupPath Path { get; private set; } = default!;

        public GroupId? ParentId { get; private set; }

        public Group? Parent { get; private set; }

        public IReadOnlyList<Group> Childrens => _childrens;

        public bool IsActive { get; private set; }

        public IReadOnlyList<AlcoholGroup> Alcohols => _alcohols;

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        public static Result<Group> Create(
            GroupId id,
            GroupName name,
            GroupPath path,
            Group? parent,
            bool isActive)
        {
            Group group = new Group(id, name, path, parent, isActive);
            return group;
        }
    }
}