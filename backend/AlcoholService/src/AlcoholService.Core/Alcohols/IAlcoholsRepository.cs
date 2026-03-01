using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Alcohols;
using CSharpFunctionalExtensions;
using Shared.Kernel;

namespace AlcoholService.Core.Alcohols
{
    public interface IAlcoholsRepository
    {
        Task<Result<Guid, Error>> CreateAsync(Alcohol alcohol, CancellationToken cancellationToken);

        Task<Result<Alcohol[], Error>> GetByIdsAsync(AlcoId[] ids, CancellationToken cancellationToken);
    }
}