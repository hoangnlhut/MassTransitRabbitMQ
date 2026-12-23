using MassRabit.Consumer.API.Abstractions.Messages.Consumers;
using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.MessageBus.Consumer.Events
{
    public class SmsNotificationConsumer : Consumer<DomainEvent.SmsNotification>
    {
        public SmsNotificationConsumer(ISender sender) : base(sender)
        {
        }
    }
}
