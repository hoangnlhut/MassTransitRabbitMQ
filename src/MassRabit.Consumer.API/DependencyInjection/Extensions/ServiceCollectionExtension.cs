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

            services.AddMassTransit(cfg =>
            {
                // Add Consumers
                cfg.AddConsumers(Assembly.GetExecutingAssembly());

                //rename exchange and queue for only consumer
                cfg.SetKebabCaseEndpointNameFormatter();

                cfg.UsingRabbitMq((context, bus) =>
                {
                    bus.Host(masstransitConfig.Host, masstransitConfig.VHost, h =>
                    {
                        h.Username(masstransitConfig.Username);
                        h.Password(masstransitConfig.Password);
                    });

                    //config receive endpoint for each consumer to create exchange and queue
                    bus.ConfigureEndpoints(context);
                });
            });
            return services;
        }
    }
}
