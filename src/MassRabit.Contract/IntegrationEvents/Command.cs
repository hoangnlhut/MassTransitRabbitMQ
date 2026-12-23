using MassRabit.Contract.Abstractions.IMessage;

namespace MassRabit.Contract.IntegrationEvents
{
    public static class Command
    {
        //Command
        public record CommandSendNotification : INotification
        {
            public Guid Id { get; set; }
            public DateTimeOffset TimeStamp { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string Type { get; set; }
            public Guid TransactionId { get; set; }
        }
    }
}
