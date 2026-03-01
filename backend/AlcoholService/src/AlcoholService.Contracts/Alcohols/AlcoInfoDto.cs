namespace AlcoholService.Contracts.Alcohols
{
    public record AlcoInfoDto(
        string Brand,
        string Country_Origin,
        string Country_Spill,
        float Price);
}