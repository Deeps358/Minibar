namespace AlcoholService.Contracts.Alcohols
{
    public record AlcoholDto
    {
        public Guid Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public float? ABV { get; init; }

        public AlcoInfoDto? AlcoInfo { get; init; }

        public Guid? ParentId { get; init; }

        public bool IsActive { get; init; }

        public DateTime CreatedAt { get; init; }

        public DateTime UpdatedAt { get; init; }
    }
}