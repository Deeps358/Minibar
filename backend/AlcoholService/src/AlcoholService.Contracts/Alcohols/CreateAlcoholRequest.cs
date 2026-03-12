namespace AlcoholService.Contracts.Alcohols
{
    public record CreateAlcoholRequest(
        string Name,
        float? ABV,
        AlcoInfoDto? Info,
        Guid[] GroupsIds,
        bool IsActive);
}