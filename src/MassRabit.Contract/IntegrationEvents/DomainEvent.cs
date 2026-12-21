using MassRabit.Contract.Abstractions.IMessage;
using System;
using System.Collections.Generic;
using System.Text;

namespace MassRabit.Contract.IntegrationEvents
{
    public static class DomainEvent
    {
        //Event
        public record EmailNotification : INotification
        {
            public Guid Id { get; set; }
            public DateTimeOffset TimeStamp { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string Type { get; set; }
            public Guid TransactionId { get; set; }
        }

        //Command
        public record SmsNotificationEvent : INotification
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
