using MassTransit;
using MassRabit.Contract.Abstractions.IMessage;
using MediatR;

namespace MassRabit.Consumer.API.Abstractions.Messages.Consumers
{
    public abstract class Consumer<TMessage> : IConsumer<TMessage> where TMessage : class, Contract.Abstractions.IMessage.INotification
    {
        private readonly ISender _sender;
        protected Consumer(ISender sender)
        {
            _sender = sender;
        }
        public async Task Consume(ConsumeContext<TMessage> context) => await _sender.Send(context.Message);

    }
}
