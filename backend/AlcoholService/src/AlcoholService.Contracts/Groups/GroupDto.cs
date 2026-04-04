namespace AlcoholService.Contracts.Groups
{
    public record GroupDto
    {
        public Guid Id { get; init; }
        public GroupNameDto Name { get; init; } = null!;
        public string Path { get; init; } = string.Empty;
        public Guid? ParentId { get; init; }
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
    }
}
