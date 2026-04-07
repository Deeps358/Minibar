using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

namespace Messaging.RabbitMQ
{
    public static class WolverineConfiguration
    {
        public static IServiceCollection AddWolverineMessaging(this IServiceCollection services, IConfiguration configuration)
        {
            string rabbitConnectionString = configuration.GetConnectionString("RabbitMQ");
            string postgresConnectionString = configuration.GetConnectionString("PostgreSQL");

            services.AddWolverine(options =>
            {
                options.UseRabbitMq(rabbitConnectionString)
                    .AutoProvision();

                options.PersistMessagesWithPostgresql(postgresConnectionString);
                options.Policies.UseDurableInboxOnAllListeners();
                options.Policies.UseDurableOutboxOnAllSendingEndpoints();
            });

            return services;
        }
    }
}
