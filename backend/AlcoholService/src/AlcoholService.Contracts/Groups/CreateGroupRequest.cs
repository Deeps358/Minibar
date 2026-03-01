namespace AlcoholService.Contracts.Groups
{
    public record CreateGroupRequest(
        string Name,
        bool IsActive);
}
