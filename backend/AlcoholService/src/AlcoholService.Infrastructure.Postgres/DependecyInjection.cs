using AlcoholService.Core.Alcohols;
using AlcoholService.Core.Database;
using AlcoholService.Core.Groups;
using AlcoholService.Infrastructure.Postgres.Database;
using AlcoholService.Infrastructure.Postgres.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AlcoholService.Infrastructure.Postgres
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<AlcoholServiceDbContext>(_ =>
                new AlcoholServiceDbContext(configuration.GetConnectionString("AlcoholServiceDevDb")!));

            services.AddScoped<IReadDbContext, AlcoholServiceDbContext>(_ =>
                new AlcoholServiceDbContext(configuration.GetConnectionString("AlcoholServiceDevDb")!));

            services.AddScoped<IAlcoholsRepository, AlcoholRepository>();
            services.AddScoped<IGroupsRepository, GroupRepository>();
            services.AddSingleton<IDbConnectionFactory, NpgsqlConnectionFactory>();
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            services.AddScoped<ITransactionManager, TransactionManager>();

            return services;
        }
    }
}