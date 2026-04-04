namespace AlcoholService.Contracts.Alcohols
{
    public record GetAllDto(List<AlcoholDto> Alcohols, int? Page, int? Size, int? AlcoCount);
}