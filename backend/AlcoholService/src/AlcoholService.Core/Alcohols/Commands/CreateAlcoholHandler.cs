using AlcoholService.Contracts.Alcohols;
using AlcoholService.Core.Abstractions;
using AlcoholService.Core.Database;
using AlcoholService.Core.Groups;
using AlcoholService.Entities;
using AlcoholService.Entities.ValueObjects.Alcohols;
using AlcoholService.Entities.ValueObjects.Groups;
using CSharpFunctionalExtensions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared.Kernel;

namespace AlcoholService.Core.Alcohols.Commands
{
    public class CreateAlcoholHandler : ICommandHandler<string, CreateAlcoholCommand>
    {
        private readonly ITransactionManager _transactionManager;
        private readonly IAlcoholsRepository _alcoholsRepository;
        private readonly IGroupsRepository _groupsRepository;
        private readonly IValidator<CreateAlcoholRequest> _validator;
        private readonly ILogger<CreateAlcoholHandler> _logger;

        public CreateAlcoholHandler(
            ITransactionManager transactionManager,
            IAlcoholsRepository alcoholsRepository,
            IGroupsRepository groupsRepository,
            IValidator<CreateAlcoholRequest> validator,
            ILogger<CreateAlcoholHandler> logger)
        {
            _transactionManager = transactionManager;
            _alcoholsRepository = alcoholsRepository;
            _groupsRepository = groupsRepository;
            _validator = validator;
            _logger = logger;
        }

        public async Task<Result<string, Error>> Handle(CreateAlcoholCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(command.Alcohol);
            if(!validationResult.IsValid)
            {
                return GeneralErrors.InvalidFieldsError("alcohol", validationResult.Errors.Select(e => e.ErrorMessage).ToArray());
            }

            AlcoId newAlcoId = AlcoId.Create();
            AlcoName newAlcoName = AlcoName.GetCurrent(command.Alcohol.Name);
            AlcoABV? newAlcoABV = command.Alcohol.ABV.HasValue ? AlcoABV.GetCurrent(command.Alcohol.ABV.Value) : null;
            AlcoInfo? newAlcoInfo = command.Alcohol.Info is not null
                ? AlcoInfo.GetCurrent(
                    command.Alcohol.Info.Brand,
                    command.Alcohol.Info.Country_Origin,
                    command.Alcohol.Info.Country_Spill,
                    command.Alcohol.Info.Price)
                : null;
            Alcohol? parent = null;

            Result<ITransactionScope, Error> transactionScopeResult = await _transactionManager.BeginTransactionAsync(cancellationToken); // открытие транзакции
            if (transactionScopeResult.IsFailure)
            {
                return transactionScopeResult.Error;
            }

            using ITransactionScope transactionScope = transactionScopeResult.Value;

            if (command.Alcohol.ParentId.HasValue)
            {
                var requestedParent = await _alcoholsRepository.GetByIdsAsync(
                    [AlcoId.GetCurrent(command.Alcohol.ParentId.Value)],
                    cancellationToken);

                if (requestedParent.IsFailure)
                {
                    transactionScope.Rollback();
                    return requestedParent.Error;
                }

                parent = requestedParent.Value[0];
            }

            GroupId[] groupIds = command.Alcohol.GroupsIds.Select(GroupId.GetCurrent).ToArray();
            var requestedGroups = await _groupsRepository.GetByIdsAsync(groupIds, cancellationToken);

            if (requestedGroups.IsFailure)
            {
                transactionScope.Rollback();
                return requestedGroups.Error;
            }

            List<AlcoholGroup> alcoGroups = new List<AlcoholGroup>();

            foreach (Group group in requestedGroups.Value)
            {
                alcoGroups.Add(AlcoholGroup.Create(newAlcoId, group.Id).Value);
            }

            Alcohol newAlcohol = Alcohol.Create(
                newAlcoId,
                newAlcoName,
                newAlcoABV,
                newAlcoInfo,
                parent,
                alcoGroups,
                command.Alcohol.IsActive)
                .Value;

            Result<Guid, Error> newAlcoResult = await _alcoholsRepository.CreateAsync(newAlcohol, cancellationToken);
            if (newAlcoResult.IsFailure)
            {
                transactionScope.Rollback();
                _logger.LogInformation($"Ошибка записи алкоголя в базу в CreateAlcoholHandler: {newAlcoResult.Error}");
                return newAlcoResult.Error;
            }

            UnitResult<Error> saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
            if(saveResult.IsFailure)
            {
                transactionScope.Rollback();
                return saveResult.Error;
            }

            var commitedResult = transactionScope.Commit();
            if (commitedResult.IsFailure)
            {
                transactionScope.Rollback();
                return commitedResult.Error;
            }

            _logger.LogInformation("Создан алкоголь с id {0}", newAlcoResult.Value);

            return string.Format("Создан алкоголь с id {0}", newAlcoResult.Value);
        }
    }
}