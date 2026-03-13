using AlcoholService.Contracts.Groups;
using AlcoholService.Core.Abstractions;
using AlcoholService.Core.Database;
using AlcoholService.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AlcoholService.Core.Groups.Queries.GetAll
{
    public class GetAllHandler : IQueryHandler<GetAllDto, GetAllQuery>
    {
        private readonly IDbConnectionFactory _factory;
        private readonly IValidator<GetAllRequest> _validator;
        private readonly IReadDbContext _readDbContext;
        private readonly ILogger<GetAllHandler> _logger;

        public GetAllHandler(
            IDbConnectionFactory factory,
            IValidator<GetAllRequest> validator,
            IReadDbContext readDbContext,
            ILogger<GetAllHandler> logger)
        {
            _factory = factory;
            _validator = validator;
            _readDbContext = readDbContext;
            _logger = logger;
        }

        public async Task<GetAllDto> Handle(GetAllQuery query, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(query.Request);
            if (!validationResult.IsValid)
            {
                return new GetAllDto(new(), query.Request.Page, query.Request.Size, null);
            }

            int page = query.Request.Page - 1 ?? 0;
            int size = query.Request.Size ?? 3;

            int groupSkip = page * size;

            int groupsCountResponce = await _readDbContext.GroupsRead.CountAsync(cancellationToken);

            IQueryable<Group> allGroupsQuery = _readDbContext.GroupsRead
                .Skip(groupSkip)
                .Take(size);

            var allGroups = await allGroupsQuery
                .Select(g => new GroupDto
                {
                    Id = g.Id.Value,
                    Name = new GroupNameDto(
                        g.Name.NameRus,
                        g.Name.NameEng),
                    Path = g.Path.Value,
                    ParentId = g.ParentId == null
                        ? null
                        : g.ParentId.Value,
                    IsActive = g.IsActive,
                    CreatedAt = g.CreatedAt,
                    UpdatedAt = g.UpdatedAt,
                })
                .ToListAsync(cancellationToken);

            return new GetAllDto(
                allGroups,
                query.Request.Page,
                query.Request.Size,
                groupsCountResponce);
        }
    }
}
