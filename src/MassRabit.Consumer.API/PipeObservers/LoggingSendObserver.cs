using MassTransit;
using Serilog;

namespace MasstransitRabbitMQ.Consumer.API.PipeObservers;

public class LoggingSendObserver : ISendObserver
{
    private const string _consumerName = "Consumer.API";
    public async Task PreSend<T>(SendContext<T> context)
        where T : class
    {
        await Task.Yield();
        Log.Information("{consumer} Sending {Message} command from {Namespace}, CorrelationId: {CorrelationId}", _consumerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public async Task PostSend<T>(SendContext<T> context)
        where T : class
    {
        await Task.Yield();
        Log.Information("{consumer} {Message} command from {Namespace} was sent, CorrelationId: {CorrelationId}", _consumerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public async Task SendFault<T>(SendContext<T> context, Exception exception)
        where T : class
    {
        await Task.Yield();
        Log.Error("{consumer} Fault on sending command {Message} from {Namespace}, Error: {Error}, CorrelationId: {CorrelationId}", _consumerName, typeof(T).Name, typeof(T).Namespace, exception.Message, context.CorrelationId);
    }
}