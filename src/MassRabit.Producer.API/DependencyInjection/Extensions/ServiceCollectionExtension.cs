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

            services.AddMassTransit(cfg =>
            {
                cfg.UsingRabbitMq((context, bus) =>
                {
                    bus.Host(masstransitConfig.Host, masstransitConfig.VHost, h =>
                    {
                        h.Username(masstransitConfig.Username);
                        h.Password(masstransitConfig.Password);
                    });


                    //Rename for RootExchange and setup for both Producer and Consumer also
                    bus.MessageTopology.SetEntityNameFormatter(new KebabCaseEntityNameFormatter());
                });
            });
            return services;
        }
    }
}
