using System.Collections.Specialized;
using System.Reflection;

namespace MyHttpServer.Framework.Handlers;

public static class RequestParameterBinder
{
    public static object?[] Bind(ParameterInfo[] parameters, NameValueCollection queryParams, NameValueCollection bodyParams)
    {
        var args = new object?[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
        {
            string parameterName = parameters[i].Name ?? string.Empty;
            string? value = bodyParams[parameterName] ?? queryParams[parameterName];

            if (value == null && parameterName.Equals("login", StringComparison.OrdinalIgnoreCase))
                value = bodyParams["email"] ?? queryParams["email"];

            if (value == null)
            {
                args[i] = null;
                continue;
            }

            Type? nullableType = Nullable.GetUnderlyingType(parameters[i].ParameterType);
            if (nullableType != null && string.IsNullOrWhiteSpace(value))
            {
                args[i] = null;
                continue;
            }

            Type targetType = nullableType ?? parameters[i].ParameterType;
            args[i] = Convert.ChangeType(value, targetType);
        }

        return args;
    }
}
