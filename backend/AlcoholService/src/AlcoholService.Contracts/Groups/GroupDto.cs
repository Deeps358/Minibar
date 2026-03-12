namespace AlcoholService.Contracts.Groups
{
    public record GroupDto(
        Guid Id,
        string Name,
        Guid? ParentId,
        bool IsActive,
        DateTime CreatedAt,
        DateTime UpdatedAt);
}
