using MassTransit;
using Serilog;

namespace MasstransitRabbitMQ.Consumer.API.PipeObservers;

public class LoggingConsumeObserver : IConsumeObserver
{
    private const string _consumerName = "Consumer.API";
    public async Task PreConsume<T>(ConsumeContext<T> context)
        where T : class
    {
        await Task.Yield();

        Log.Information("{consumer} Consuming {Message} message from {Namespace}, CorrelationId: {CorrelationId}",
            _consumerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public Task PostConsume<T>(ConsumeContext<T> context)
        where T : class
        => Task.CompletedTask;

    public Task ConsumeFault<T>(ConsumeContext<T> context, Exception exception)
        where T : class
        => Task.CompletedTask;
}
