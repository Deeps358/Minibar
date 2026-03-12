namespace AlcoholService.Contracts.Groups
{
    public record CreateGroupRequest(
        string Name,
        Guid? ParentId,
        bool IsActive);
}
