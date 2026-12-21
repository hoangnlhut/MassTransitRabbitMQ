using MassRabit.Consumer.API.Abstractions.Messages.Consumers;
using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.MessageBus.Consumer.Events
{
    public class SendEmailWhenReceivedEmailEventConsumer : Consumer<DomainEvent.EmailNotification>
    {
        public SendEmailWhenReceivedEmailEventConsumer(ISender sender) : base(sender)
        {
        }
    }
}
