using AlcoholService.Contracts.Alcohols;
using AlcoholService.Core.Abstractions;
using AlcoholService.Core.Database;
using AlcoholService.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AlcoholService.Core.Alcohols.Queries.GetAll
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
            if(!validationResult.IsValid)
            {
                return new GetAllDto(new(), query.Request.Page, query.Request.Size, null);
            }

            int page = query.Request.Page - 1 ?? 0;
            int size = query.Request.Size ?? 3;

            int alcoSkip = page * size;

            int alcoholsCountResponce = await _readDbContext.AlcoholsRead.CountAsync(cancellationToken);

            IQueryable<Alcohol> allAlcoQuery = _readDbContext.AlcoholsRead
                .Skip(alcoSkip)
                .Take(size);

            var allAlco = await allAlcoQuery
                .Select(a => new AlcoholDto
                {
                    Id = a.Id.Value,
                    Name = a.Name.Value,
                    ABV = a.ABV.Value,
                    AlcoInfo = new AlcoInfoDto(
                        a.Info.Brand,
                        a.Info.Country_Origin,
                        a.Info.Country_Spill,
                        a.Info.Price.Value),
                    ParentId = a.ParentId.Value,
                    IsActive = a.IsActive,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt,
                })
                .ToListAsync(cancellationToken);

            return new GetAllDto(
                allAlco,
                query.Request.Page,
                query.Request.Size,
                alcoholsCountResponce);
        }
    }
}