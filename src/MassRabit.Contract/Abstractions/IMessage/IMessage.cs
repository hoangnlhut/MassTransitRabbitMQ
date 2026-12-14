using MassTransit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MassRabit.Contract.Abstractions.IMessage
{
    [ExcludeFromTopology]
    public interface IMessage
    {
        public Guid Id { get; set; }
        public DateTimeOffset TimeStamp { get; set; }

    }
}
