using MassRabit.Consumer.API.DependencyInjection.Options;
using MassRabit.Consumer.API.MessageBus.Consumer.Events;
using MassTransit;
using System.Reflection;

namespace MassRabit.Consumer.API.DependencyInjection.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddConfigureMediatR(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
            });

            return services;
        }

        public static IServiceCollection AddConfigMasstransitRabbitMQ(this IServiceCollection services, IConfiguration configuration)
        {
            var masstransitConfig = new MasstransitConfiguration();
            configuration.GetSection(nameof(MasstransitConfiguration)).Bind(masstransitConfig);

            services.AddMassTransit(mt =>
            {
                // Add Consumers
                mt.AddConsumers(Assembly.GetExecutingAssembly());

                mt.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(masstransitConfig.Host, masstransitConfig.VHost, h =>
                    {
                        h.Username(masstransitConfig.Username);
                        h.Password(masstransitConfig.Password);
                    });

                    //config receive endpoint for each consumer
                    cfg.ConfigureEndpoints(context);
                });
            });
            return services;
        }
    }
}
