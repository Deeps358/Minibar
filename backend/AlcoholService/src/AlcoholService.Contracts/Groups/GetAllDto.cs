namespace AlcoholService.Contracts.Groups
{
    public record GetAllDto(List<GroupDto> Groups, int? Page, int? Size, int? GroupCount);
}
