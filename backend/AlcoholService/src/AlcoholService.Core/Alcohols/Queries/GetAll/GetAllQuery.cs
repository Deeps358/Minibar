using AlcoholService.Contracts.Alcohols;
using AlcoholService.Core.Abstractions;

namespace AlcoholService.Core.Alcohols.Queries.GetAll
{
    public record GetAllQuery(GetAllRequest Request) : IQuery;
}