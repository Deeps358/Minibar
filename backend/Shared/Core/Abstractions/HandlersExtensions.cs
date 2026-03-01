using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Abstractions
{
    public static class HandlersExtensions
    {
        public static IServiceCollection AddHandlers(this IServiceCollection services, params Assembly[] assemblies)
        {
            services.Scan(scan => scan.FromAssemblies(assemblies)
                .AddClasses(classes => classes
                    .AssignableToAny(typeof(ICommandHandler<,>), typeof(ICommandHandler<>), typeof(IQueryHandler<,>))) // сам зарегистрирует в DI все command и query хэндлеры (реализации интерфейса)
                .AsSelfWithInterfaces()
                .WithScopedLifetime());

            return services;
        }
    }
}
