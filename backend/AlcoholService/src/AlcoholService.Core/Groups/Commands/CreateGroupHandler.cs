using AlcoholService.Contracts.Groups;
using AlcoholService.Core.Abstractions;
using AlcoholService.Core.Database;
using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Groups;
using CSharpFunctionalExtensions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared.Kernel;

namespace AlcoholService.Core.Groups.Commands
{
    public class CreateGroupHandler : ICommandHandler<string, CreateGroupCommand>
    {
        private readonly ITransactionManager _transactionManager;
        private readonly IGroupsRepository _groupsRepository;
        private readonly IValidator<CreateGroupRequest> _validator;
        private readonly ILogger<CreateGroupHandler> _logger;

        public CreateGroupHandler(
            ITransactionManager transactionManager,
            IGroupsRepository groupsRepository,
            IValidator<CreateGroupRequest> validator,
            ILogger<CreateGroupHandler> logger)
        {
            _transactionManager = transactionManager;
            _groupsRepository = groupsRepository;
            _validator = validator;
            _logger = logger;
        }

        public async Task<Result<string, Error>> Handle(CreateGroupCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(command.Group);
            if (!validationResult.IsValid)
            {
                return GeneralErrors.InvalidFieldsError("group", validationResult.Errors.Select(e => e.ErrorMessage).ToArray());
            }

            var transactionScopeResult = await _transactionManager.BeginTransactionAsync(cancellationToken);
            if (transactionScopeResult.IsFailure)
            {
                return transactionScopeResult.Error;
            }

            using ITransactionScope transactionScope = transactionScopeResult.Value;

            GroupId newGroupId = GroupId.Create();
            GroupName newGroupName = GroupName.GetCurrent(
                command.Group.NameRus,
                command.Group.NameEng);

            Group? parent = null;

            if (command.Group.ParentId.HasValue)
            {
                var requestedParent = await _groupsRepository.GetByIdsAsync(
                    [GroupId.GetCurrent(command.Group.ParentId.Value)],
                    cancellationToken);

                if (requestedParent.IsFailure)
                {
                    return requestedParent.Error;
                }

                parent = requestedParent.Value[0];
            }

            GroupPath newGroupPath = GroupPath.Create(parent?.Path, newGroupName);

            Group newGroup = Group.Create(
                newGroupId,
                newGroupName,
                newGroupPath,
                parent,
                command.Group.IsActive)
                .Value;

            Result<Guid, Error> newGroupResult = await _groupsRepository.AddAsync(newGroup, cancellationToken);
            if (newGroupResult.IsFailure)
            {
                _logger.LogInformation($"Ошибка записи группы в базу в CreateGroupHandler: {newGroupResult.Error}");
                return newGroupResult.Error;
            }

            UnitResult<Error> saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
            if (saveResult.IsFailure)
            {
                return saveResult.Error;
            }

            var commitedResult = transactionScope.Commit();
            if (commitedResult.IsFailure)
            {
                return commitedResult.Error;
            }

            _logger.LogInformation("Создана группа с id {0}", newGroupResult.Value);

            return string.Format("Создана группа с id {0}", newGroupResult.Value);
        }
    }
}
