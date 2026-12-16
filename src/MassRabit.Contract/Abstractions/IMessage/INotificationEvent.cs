using MassTransit;
using System;
using System.Collections.Generic;
using System.Text;

namespace MassRabit.Contract.Abstractions.IMessage
{
    [ExcludeFromTopology]
    public interface INotificationEvent : IMessage
    {

    }
}
