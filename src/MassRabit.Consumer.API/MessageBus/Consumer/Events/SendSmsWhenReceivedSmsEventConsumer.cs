using MassRabit.Consumer.API.Abstractions.Messages.Consumers;
using MassRabit.Contract.IntegrationEvents;

namespace MassRabit.Consumer.API.MessageBus.Consumer.Events
{
    public class SendSmsWhenReceivedSmsEventConsumer : Consumer<DomainEvent.SmsNotificationEvent>
    {
        public SendSmsWhenReceivedSmsEventConsumer()
        {
            
        }
    }
}
