using MassTransit;
using Serilog;

namespace MasstransitRabbitMQ.Consumer.API.PipeObservers;

public class LoggingPublishObserver : IPublishObserver
{
    private const string _consumerName = "Consumer.API";
    public async Task PrePublish<T>(PublishContext<T> context)
        where T : class
    {
        await Task.Yield();

        Log.Information("{consumer} Publishing {Message} event from {Namespace}, CorrelationId: {CorrelationId}",
            _consumerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public async Task PostPublish<T>(PublishContext<T> context)
        where T : class
    {
        await Task.Yield();

        Log.Information("{consumer} {MessageType} event, from {Namespace} was published, CorrelationId: {CorrelationId}",
            _consumerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public async Task PublishFault<T>(PublishContext<T> context, Exception exception)
        where T : class
    {
        await Task.Yield();

        Log.Error("{consumer} Fault on publishing message {Message} from {Namespace}, Error: {Error}, CorrelationId: {CorrelationId}",
            _consumerName, typeof(T).Name, typeof(T).Namespace, exception.Message, context.CorrelationId);
    }
}