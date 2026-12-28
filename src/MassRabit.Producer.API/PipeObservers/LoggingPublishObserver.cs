using MassTransit;
using Serilog;

namespace MassRabit.Producer.API.PipeObservers;

public class LoggingPublishObserver : IPublishObserver
{
    private const string _producerName = "Producer.API";
    public async Task PrePublish<T>(PublishContext<T> context)
        where T : class
    {
        await Task.Yield();

        Log.Information("{producer} Publishing {Message} event from {Namespace}, CorrelationId: {CorrelationId}",
            _producerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public async Task PostPublish<T>(PublishContext<T> context)
        where T : class
    {
        await Task.Yield();

        Log.Information("{producer} {Message} event, from {Namespace} was published, CorrelationId: {CorrelationId}",
            _producerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public async Task PublishFault<T>(PublishContext<T> context, Exception exception)
        where T : class
    {
        await Task.Yield();

        Log.Error("{producer} Fault on publishing message {Message} from {Namespace}, Error: {Error}, CorrelationId: {CorrelationId}",
            _producerName, typeof(T).Name, typeof(T).Namespace, exception.Message, context.CorrelationId);
    }
}