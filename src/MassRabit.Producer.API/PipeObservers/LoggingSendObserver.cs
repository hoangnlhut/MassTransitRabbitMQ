using MassTransit;
using Serilog;

namespace MassRabit.Producer.API.PipeObservers;

public class LoggingSendObserver : ISendObserver
{
    private const string _producerName = "Producer.API";
    public async Task PreSend<T>(SendContext<T> context)
        where T : class
    {
        await Task.Yield();
        Log.Information("{producer} Sending {Message} command from {Namespace}, CorrelationId: {CorrelationId}", _producerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public async Task PostSend<T>(SendContext<T> context)
        where T : class
    {
        await Task.Yield();
        Log.Information("{producer} {MessageType} command from {Namespace} was sent, CorrelationId: {CorrelationId}", _producerName, typeof(T).Name, typeof(T).Namespace, context.CorrelationId);
    }

    public async Task SendFault<T>(SendContext<T> context, Exception exception)
        where T : class
    {
        await Task.Yield();
        Log.Error("{producer} Fault on sending command {Message} from {Namespace}, Error: {Error}, CorrelationId: {CorrelationId}", _producerName, typeof(T).Name, typeof(T).Namespace, exception.Message, context.CorrelationId);
    }
}