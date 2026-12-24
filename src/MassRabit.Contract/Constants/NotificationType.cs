using System;
using System.Collections.Generic;
using System.Text;

namespace MassRabit.Contract.Constants
{
    public static class NotificationType
    {
        public static string sms => nameof(sms);
        public static string email => nameof(email);
        public static string fax => nameof(fax);
    }
}
