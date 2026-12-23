using MassRabit.Consumer.API.Abstractions.Messages.Consumers;
using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.MessageBus.Consumer.Commands
{
    public class CommandSendNotificationConsumer : Consumer<Command.CommandSendNotification>
    {
        public CommandSendNotificationConsumer(ISender sender) : base(sender)
        {
        }
    }
}
