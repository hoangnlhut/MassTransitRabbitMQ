using MassTransit;
using System.Reflection;

namespace MassRabit.Consumer.API.DependencyInjection.Extensions
{
    public static class NameFormatterExtension
    {
        public static string ToKebabCaseString(this MemberInfo member)
        {
            return KebabCaseEndpointNameFormatter.Instance.SanitizeName(member.Name);
        }
    }

    public class KebabCaseEntityNameFormatter : IEntityNameFormatter
    {
        public string FormatEntityName<T>()
        {
            return typeof(T).ToKebabCaseString();
        }
    }
}
