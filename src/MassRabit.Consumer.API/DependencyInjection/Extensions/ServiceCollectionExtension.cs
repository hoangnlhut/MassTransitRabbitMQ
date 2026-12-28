using CorrelationId.Abstractions;
using MassRabit.Consumer.API.DependencyInjection.Options;
using MassRabit.Consumer.API.MessageBus.Consumer.Events;
using MassRabit.Contract.Abstractions.IMessage;
using MassRabit.Contract.Constants;
using MassRabit.Contract.JsonConverters;
using MassTransit;
using MassTransit.Configuration;
using MasstransitRabbitMQ.Consumer.API.PipeObservers;
using Newtonsoft.Json;
using RabbitMQ.Client;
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

                // add only one consumer for testing purpose
                //cfg.AddConsumer<SmsNotificationConsumer>();

                //rename exchange and queue for only consumer
                /* 
                 * Exchange: SendEmaiWhenReceivedEmailEvent => Exchange: send-email-when-received-email-event
                 * Queue:    SendEmaiWhenReceivedEmailEvent => Queue: send-email-when-received-email-event
                 */
                cfg.SetKebabCaseEndpointNameFormatter();
                
                cfg.UsingRabbitMq((context, bus) =>
                {
                    bus.Host(masstransitConfig.Host, masstransitConfig.VHost, h =>
                    {
                        h.Username(masstransitConfig.Username);
                        h.Password(masstransitConfig.Password);
                    });

                    #region Config for topic mode
                    //Receive for Sms
                    bus.ReceiveEndpoint(masstransitConfig.SmsQueueName, re =>
                    {
                        re.ConfigureConsumeTopology = false;
                        re.ConfigureConsumer<SmsNotificationConsumer>(context);

                        re.Bind(masstransitConfig.ExchangeName, e =>
                        {
                            e.Durable = true; //defaut true
                            e.AutoDelete = false; //default false
                            e.RoutingKey = NotificationType.sms;
                            e.ExchangeType = ExchangeType.Topic; // default fanout
                        });
                    });

                    //Receive for Email
                    bus.ReceiveEndpoint(masstransitConfig.EmailQueueName, re =>
                    {
                        re.ConfigureConsumeTopology = false;
                        re.ConfigureConsumer<EmailNotificationConsumer>(context);

                        re.Bind(masstransitConfig.ExchangeName, e =>
                        {
                            e.Durable = true; //defaut true
                            e.AutoDelete = false; //default false
                            e.RoutingKey = NotificationType.email;
                            e.ExchangeType = ExchangeType.Topic; // default fanout
                        });
                    });

                    //Receive for FAx
                    bus.ReceiveEndpoint(masstransitConfig.FaxQueueName, re =>
                    {
                        re.ConfigureConsumeTopology = false;
                        re.ConfigureConsumer<FaxNotificationConsumer>(context);

                        re.Bind(masstransitConfig.ExchangeName, e =>
                        {
                            e.Durable = true; //defaut true
                            e.AutoDelete = false; //default false
                            e.RoutingKey = NotificationType.fax;
                            e.ExchangeType = ExchangeType.Topic; // default fanout
                        });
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
                    bus.ConfigureSend(pipe => pipe.AddPipeSpecification(new DelegatePipeSpecification<SendContext<INotification>>(ctx =>
                    {
                        var accessor = context.GetRequiredService<ICorrelationContextAccessor>();
                        ctx.CorrelationId = new(accessor.CorrelationContext.CorrelationId);
                    })));

                    //Configure CorrelationId for publish events forward
                    bus.ConfigurePublish(pipe => pipe.AddPipeSpecification(new DelegatePipeSpecification<PublishContext<INotification>>(ctx =>
                    {
                        ctx.CorrelationId = ctx.InitiatorId;
                    })));
                    #endregion

                    //Rename for RootExchange and setup for Consumer also
                    bus.MessageTopology.SetEntityNameFormatter(new KebabCaseEntityNameFormatter());

                    //config receive endpoint for each consumer to create exchange and queue
                    bus.ConfigureEndpoints(context);
                });
            });
            return services;
        }
    }
}
