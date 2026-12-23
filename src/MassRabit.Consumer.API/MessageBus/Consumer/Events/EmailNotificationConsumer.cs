using MassRabit.Consumer.API.Abstractions.Messages.Consumers;
using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.MessageBus.Consumer.Events
{
    public class EmailNotificationConsumer : Consumer<DomainEvent.EmailNotification>
    {
        public EmailNotificationConsumer(ISender sender) : base(sender)
        {
        }
    }
}
