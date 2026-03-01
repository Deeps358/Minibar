namespace AlcoholService.Contracts.Alcohols
{
    public record CreateAlcoholRequest(
        string Name,
        float? ABV,
        AlcoInfoDto? Info,
        Guid? ParentId,
        Guid[] GroupsIds,
        bool IsActive);
}