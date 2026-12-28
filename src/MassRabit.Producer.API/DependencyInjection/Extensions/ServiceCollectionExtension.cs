using CorrelationId.Abstractions;
using MassRabit.Contract.Abstractions.IMessage;
using MassRabit.Contract.IntegrationEvents;
using MassRabit.Contract.JsonConverters;
using MassRabit.Producer.API.DependencyInjection.Options;
using MassRabit.Producer.API.PipeObservers;
using MassTransit;
using MassTransit.Configuration;
using Newtonsoft.Json;
using RabbitMQ.Client;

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

                    #region Config for topic mode
                    bus.Message<INotification>(x => x.SetEntityName(masstransitConfig.ExchangeName));

                    bus.Publish<INotification>(x =>
                    {
                        x.Durable = true; //defaut true
                        x.AutoDelete = false; //default false
                        x.ExchangeType = ExchangeType.Topic;
                    });

                    bus.Send<INotification>(x =>
                    {
                        //use type fied of message for routing key : email | sms |.....
                        x.UseRoutingKeyFormatter(context => context.Message.Type.ToString());
                    });
                    #endregion

                    #region config for tracing log
                    bus.UseNewtonsoftJsonSerializer();

                    bus.ConfigureNewtonsoftJsonSerializer(settings =>
                    {
                        settings.Converters.Add(new TypeNameHandlingConverter(TypeNameHandling.Objects));
                        settings.Converters.Add(new DateOnlyJsonConverter());
                        settings.Converters.Add(new ExpirationDateOnlyJsonConverter());
                        return settings;
                    });

                    bus.ConfigureNewtonsoftJsonDeserializer(settings =>
                    {
                        settings.Converters.Add(new TypeNameHandlingConverter(TypeNameHandling.Objects));
                        settings.Converters.Add(new DateOnlyJsonConverter());
                        settings.Converters.Add(new ExpirationDateOnlyJsonConverter());
                        return settings;
                    });


                    bus.ConnectReceiveObserver(new LoggingReceiveObserver());
                    bus.ConnectConsumeObserver(new LoggingConsumeObserver());
                    bus.ConnectPublishObserver(new LoggingPublishObserver());
                    bus.ConnectSendObserver(new LoggingSendObserver());

                    //Configure CorrelationId for send commands
                    bus.ConfigureSend(pipe => pipe.AddPipeSpecification( new DelegatePipeSpecification<SendContext<INotification>>( ctx =>
                    {
                        var accessor = context.GetRequiredService<ICorrelationContextAccessor>();
                        ctx.CorrelationId = new(accessor.CorrelationContext.CorrelationId);
                    })));

                    //Configure CorrelationId for BEGIN publish event
                    // Cách này không chuẩn lắm vì cứ chuyển sang một bên lại sinh ra một id mới thì cũng khó trace

                    //bus.ConfigurePublish(pipe => pipe.AddPipeSpecification(new DelegatePipeSpecification<PublishContext<INotification>>(ctx =>
                    //{
                    //    var accessor = context.GetRequiredService<ICorrelationContextAccessor>();
                    //    ctx.CorrelationId = new(accessor.CorrelationContext.CorrelationId);
                    //})));

                    //Configure CorrelationId for publish events forward
                    bus.ConfigurePublish(pipe => pipe.AddPipeSpecification(new DelegatePipeSpecification<PublishContext<INotification>>(ctx =>
                    {
                        ctx.CorrelationId = ctx.InitiatorId;
                    })));
                    #endregion


                    //Rename for RootExchange and setup for both Producer and Consumer also
                    bus.MessageTopology.SetEntityNameFormatter(new KebabCaseEntityNameFormatter());
                });
            });
            return services;
        }
    }
}
