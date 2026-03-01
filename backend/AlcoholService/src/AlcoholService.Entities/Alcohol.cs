using AlcoholService.Entities.ValueObjects.Alcohols;
using CSharpFunctionalExtensions;

namespace AlcoholService.Entities
{
    public class Alcohol
    {
        private readonly List<Alcohol> _childrens = [];

        private readonly List<AlcoholGroup> _groups = [];

        public Alcohol()
        {
            // efcore
        }

        public Alcohol(
            AlcoId id,
            AlcoName name,
            AlcoABV? abv,
            AlcoInfo? info,
            Alcohol? parent,
            IEnumerable<AlcoholGroup> groups,
            bool isActive)
        {
            Id = id;
            Name = name;
            ABV = abv;
            Info = info;
            Parent = parent;
            IsActive = isActive;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public AlcoId Id { get; private set; } = null!;

        public AlcoName Name { get; private set; } = null!;

        public AlcoABV? ABV { get; private set; }

        public AlcoInfo? Info { get; private set; }

        public AlcoId? ParentId { get; private set; }

        public Alcohol? Parent { get; private set; }

        public IReadOnlyList<Alcohol> Childrens => _childrens;

        public IReadOnlyList<AlcoholGroup> Groups => _groups;

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        public static Result<Alcohol> Create(
            AlcoId id,
            AlcoName name,
            AlcoABV? abv,
            AlcoInfo? info,
            Alcohol? parent,
            IEnumerable<AlcoholGroup> groups,
            bool isActive)
        {
            Alcohol alcohol = new Alcohol(id, name, abv, info, parent, groups, isActive);
            return alcohol;
        }
    }
}