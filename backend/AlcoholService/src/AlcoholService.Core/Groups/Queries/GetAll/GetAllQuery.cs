using AlcoholService.Contracts.Groups;
using AlcoholService.Core.Abstractions;

namespace AlcoholService.Core.Groups.Queries.GetAll
{
    public record GetAllQuery(GetAllRequest Request) : IQuery;
}
