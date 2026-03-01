using CSharpFunctionalExtensions;
using Shared.Kernel;

namespace AlcoholService.Core.Database
{
    public interface ITransactionManager
    {
        Task<Result<ITransactionScope, Error>> BeginTransactionAsync(CancellationToken cancellationToken);

        Task<UnitResult<Error>> SaveChangesAsync(CancellationToken cancellationToken);
    }
}