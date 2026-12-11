using MassRabit.Producer.API.DependencyInjection.Options;
using MassTransit;

namespace MassRabit.Producer.API.DependencyInjection.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddConfigMasstransitRabbitMQ(this IServiceCollection services, IConfiguration configuration)
        {
            var masstransitConfig = new MasstransitConfiguration();
            configuration.GetSection(nameof(MasstransitConfiguration)).Bind(masstransitConfig);

            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(masstransitConfig.Host, masstransitConfig.VHost, h =>
                    {
                        h.Username(masstransitConfig.Username);
                        h.Password(masstransitConfig.Password);
                    });
                });
            });
            return services;
        }
    }
}
