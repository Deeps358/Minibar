using AlcoholService.Core.Database;
using AlcoholService.Core.Groups;
using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Groups;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using Npgsql;
using Shared.Kernel;

namespace AlcoholService.Infrastructure.Postgres.Repositories
{
    public class GroupRepository : IGroupsRepository
    {
        private readonly AlcoholServiceDbContext _dbContext;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<GroupRepository> _logger;

        public GroupRepository(
            AlcoholServiceDbContext dbContext,
            IDbConnectionFactory connectionFactory,
            ILogger<GroupRepository> logger)
        {
            _dbContext = dbContext;
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        public async Task<Result<Guid, Error>> CreateAsync(Group group, CancellationToken cancellationToken)
        {
            try
            {
                EntityEntry<Group> addedGroup = await _dbContext.Groups.AddAsync(group, cancellationToken);

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("В базу добавлена новая группа с Id = {0}", addedGroup.Entity.Id.Value);

                return addedGroup.Entity.Id.Value;
            }
            catch (DbUpdateException dbex)
            {
                var pgEx = dbex.InnerException as PostgresException;
                if (pgEx?.SqlState == "23505")
                {
                    _logger.LogInformation(pgEx.ConstraintName, "Сработал индекс уникальности при создании группы в БД");
                    return pgEx.ConstraintName switch
                    {
                        "IX_groups_name" => Error.Conflict("groups.duplicate.name", ["В системе уже есть группа с таким названием!"]),
                        _ => Error.Conflict("groups.duplicate.field", ["В системе уже есть группа с таким *ОШИБКА*"])
                    };
                }

                return Error.Failure("group.incorrect.DB", ["Ошибка добавления группы в базу"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Необработанная ошибка в GroupRepository в CreateAsync");

                return Error.Failure("group.incorrect.DB", ["Необработанная ошибка добавления группы в базу"]);
            }
        }

        public async Task<Result<Group[], Error>> GetByIdsAsync(GroupId[] ids, CancellationToken cancellationToken)
        {
            try
            {
                Group[] receivedGroups = await _dbContext.Groups
                    .Where(g => ids.Contains(g.Id))
                    .ToArrayAsync(cancellationToken);

                GroupId[] missingIds = ids
                    .Except(receivedGroups.Select(g => g.Id))
                    .ToArray();

                if (missingIds.Length > 0)
                {
                    string stringMissedIds = string.Join(", ", missingIds.Select(i => i.Value).ToArray());
                    _logger.LogInformation("Группа с id = {0} не найдена в GroupRepository, GetByIdsAsync!", stringMissedIds);
                    return Error.NotFound("group.not_found.ids", [$"Группа с id = {stringMissedIds} не найдены!"]);
                }

                string stringIds = string.Join(", ", ids.Select(i => i.Value).ToArray());

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Получена группа с id = {0} в GroupRepository, GetByIdsAsync", stringIds);

                return receivedGroups;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Необработанная ошибка при получении группы по id из БД в GroupRepository, GetByIdsAsync");

                return Error.Failure("group.incorrect.DB", ["Ошибка при получении группы из базы"]);
            }
        }
    }
}
