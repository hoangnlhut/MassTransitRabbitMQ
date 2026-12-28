using MassTransit;
using Serilog;

namespace MasstransitRabbitMQ.Consumer.API.PipeObservers;

public class LoggingReceiveObserver : IReceiveObserver
{
    private const string ExchangeKey = "RabbitMQ-ExchangeName";
    private const string _consumerName = "Consumer.API";

    public async Task PreReceive(ReceiveContext context)
    {
        await Task.Yield();

        Log.Information("{consumer} Receiving message from exchange {Exchange}, Redelivered: {Redelivered}, CorrelationId: {CorrelationId}",
            _consumerName, context.TransportHeaders.Get<string>(ExchangeKey), context.Redelivered, context.GetCorrelationId());
    }

    public async Task PostReceive(ReceiveContext context)
    {
        await Task.Yield();

        Log.Information("{consumer} Message was received from exchange {Exchange}, Redelivered: {Redelivered}, CorrelationId: {CorrelationId}",
            _consumerName, context.TransportHeaders.Get<string>(ExchangeKey), context.Redelivered, context.GetCorrelationId());
    }

    public async Task PostConsume<T>(ConsumeContext<T> context, TimeSpan duration, string consumerType)
        where T : class
    {
        await Task.Yield();

        Log.Information("{consumer} {Message} message from {Namespace} was consumed by {ConsumerType}, Duration: {Duration}s, CorrelationId: {CorrelationId}",
            _consumerName, typeof(T).Name, typeof(T).Namespace, consumerType, duration.TotalSeconds, context.CorrelationId);
    }

    public async Task ConsumeFault<T>(ConsumeContext<T> context, TimeSpan duration, string consumerType, Exception exception)
        where T : class
    {
        await Task.Yield();

        Log.Error("{consumer} Fault on consuming message {Message} from {Namespace} by {ConsumerType}, Duration: {Duration}s, Error: {Error}, CorrelationId: {CorrelationId}",
            _consumerName, typeof(T).Name, typeof(T).Namespace, consumerType, duration.TotalSeconds, exception.Message, context.CorrelationId);
    }

    public async Task ReceiveFault(ReceiveContext context, Exception exception)
    {
        await Task.Yield();

        Log.Error("{consumer} Fault on receiving message from exchange {Exchange}, Redelivered: {Redelivered}, Error: {Error}, CorrelationId: {CorrelationId}",
            _consumerName, context.TransportHeaders.Get<string>(ExchangeKey), context.Redelivered, exception.Message, context.GetCorrelationId() ?? new());
    }
}