using MassTransit;

namespace MassRabit.Contract.Abstractions.IMessage
{
    [ExcludeFromTopology]
    public interface INotification : IMessage
    {

    }
}
