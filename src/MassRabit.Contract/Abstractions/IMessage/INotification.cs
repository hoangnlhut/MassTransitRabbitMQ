using MassTransit;

namespace MassRabit.Contract.Abstractions.IMessage
{
    //[ExcludeFromTopology]
    public interface INotification : IMessage
    {
        public Guid Id { get; set; }
        public DateTimeOffset TimeStamp { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public Guid TransactionId { get; set; }
    }
}
