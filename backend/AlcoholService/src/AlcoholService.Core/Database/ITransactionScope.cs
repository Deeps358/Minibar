using CSharpFunctionalExtensions;
using Shared.Kernel;

namespace AlcoholService.Core.Database
{
    public interface ITransactionScope : IDisposable
{
    UnitResult<Error> Commit();

    UnitResult<Error> Rollback();
}
}