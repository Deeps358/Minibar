using AlcoholService.Core.Alcohols;
using AlcoholService.Core.Database;
using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Alcohols;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using Npgsql;
using Shared.Kernel;

namespace AlcoholService.Infrastructure.Postgres.Repositories
{
    public class AlcoholRepository : IAlcoholsRepository
    {
        private readonly AlcoholServiceDbContext _dbContext;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<AlcoholRepository> _logger;

        public AlcoholRepository(
            AlcoholServiceDbContext dbContext,
            IDbConnectionFactory connectionFactory,
            ILogger<AlcoholRepository> logger)
        {
            _dbContext = dbContext;
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        public async Task<Result<Guid, Error>> CreateAsync(Alcohol alcohol, CancellationToken cancellationToken)
        {
            try
            {
                EntityEntry<Alcohol> addedAlcohol = await _dbContext.Alcohols.AddAsync(alcohol, cancellationToken);

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("В базу добавлен новый алкоголь с Id = {0}", addedAlcohol.Entity.Id.Value);

                return addedAlcohol.Entity.Id.Value;
            }
            catch (DbUpdateException dbex)
            {
                var pgEx = dbex.InnerException as PostgresException;
                if (pgEx?.SqlState == "23505")
                {
                    _logger.LogInformation(pgEx.ConstraintName, "Сработал индекс уникальности при создании алкоголя в БД");
                    return pgEx.ConstraintName switch
                    {
                        "IX_alcohols_name" => Error.Conflict("alcohols.duplicate.name", ["В системе уже есть алкоголь с таким названием!"]),
                        _ => Error.Conflict("alcohols.duplicate.field", ["В системе уже есть алкоголь с таким *ОШИБКА*"])
                    };
                }

                return Error.Failure("alcohol.incorrect.DB", ["Ошибка добавления алкоголя в базу"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Необработанная ошибка в AlcoholRepository в CreateAsync");

                return Error.Failure("alcohol.incorrect.DB", ["Необработанная ошибка добавления алкоголя в базу"]);
            }
        }

        public async Task<Result<Alcohol[], Error>> GetByIdsAsync(AlcoId[] ids, CancellationToken cancellationToken)
        {
            try
            {
                Alcohol[] receivedAlcohols = await _dbContext.Alcohols
                    .Where(a => ids.Contains(a.Id))
                    .ToArrayAsync(cancellationToken);

                AlcoId[] missingIds = ids
                    .Except(receivedAlcohols
                    .Select(a => a.Id))
                    .ToArray();

                if (missingIds.Length > 0) // нашли не всё что дали на вход
                {
                    string stringMissedIds = string.Join(", ", missingIds.Select(i => i.Value).ToArray());
                    _logger.LogInformation("Алкоголь с id = {0} не найден в AlcoholRepository, GetByIdsAsync!", stringMissedIds);
                    return Error.NotFound("alcohol.not_found.ids", [$"Алкоголь с id = {stringMissedIds} не найдены!"]);
                }

                string stringIds = string.Join(", ", ids.Select(i => i.Value).ToArray());

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Получен алкоголь с id = {0} в AlcoholRepository, GetByIdsAsync", stringIds);

                return receivedAlcohols;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Необработанная ошибка при получении алкоголя по id из БД в AlcoholRepository, GetByIdsAsync");

                return Error.Failure("alcohol.incorrect.DB", ["Ошибка при получении алкоголя из базы"]);
            }
        }
    }
}