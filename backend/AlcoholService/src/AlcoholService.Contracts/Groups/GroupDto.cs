namespace AlcoholService.Contracts.Groups
{
    public record GroupDto(
        Guid Id,
        string Name,
        bool IsActive,
        DateTime CreatedAt,
        DateTime UpdatedAt);
}
