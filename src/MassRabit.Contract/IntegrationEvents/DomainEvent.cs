using MassRabit.Contract.Abstractions.IMessage;
using System;
using System.Collections.Generic;
using System.Text;

namespace MassRabit.Contract.IntegrationEvents
{
    public static class DomainEvent
    {
        public record EmailNotification : INotificationEvent
        {
            public Guid Id { get; set; }
            public DateTimeOffset TimeStamp { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string Type { get; set; }
            public Guid TransactionId { get; set; }
        }

        public record SmsNotification : INotificationEvent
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
