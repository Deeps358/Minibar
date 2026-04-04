using AlcoholService.Core;
using Shared.Kernel;

namespace AlcoholService.Web
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddProgramDependencies(this IServiceCollection services)
        {
            services.AddWebDependencies();
            services.AddApplication();

            return services;
        }

        public static IServiceCollection AddWebDependencies(this IServiceCollection services)
        {
            services.AddCors();
            services.AddControllers();
            services.AddOpenApi(options =>
            {
                options.AddSchemaTransformer((schema, context, _) =>
                {
                    if (context.JsonTypeInfo.Type == typeof(Envelope<Error>))
                    {
                        if (schema.Properties.TryGetValue("error", out var errorsProp))
                        {
                            errorsProp.Items.Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.Schema,
                                Id = "Error"
                            };
                        }
                    }

                    return Task.CompletedTask;
                });
            });

            return services;
        }
    }
}