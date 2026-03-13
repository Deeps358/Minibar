namespace AlcoholService.Contracts.Alcohols
{
    public record CreateAlcoholRequest(
        string Name,
        float? ABV,
        AlcoInfoDto? Info,
        Guid GroupId,
        bool IsActive);
}