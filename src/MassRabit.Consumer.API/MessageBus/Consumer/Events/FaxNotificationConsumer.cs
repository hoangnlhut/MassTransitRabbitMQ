using MassRabit.Consumer.API.Abstractions.Messages.Consumers;
using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.MessageBus.Consumer.Events
{
    public class FaxNotificationConsumer : Consumer<DomainEvent.FaxNotification>
    {
        public FaxNotificationConsumer(ISender sender) : base(sender)
        {
        }
    }
}
