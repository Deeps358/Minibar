namespace AlcoholService.Contracts.Groups
{
    public record CreateGroupRequest(
        string NameEng,
        string NameRus,
        Guid? ParentId,
        bool IsActive);
}
