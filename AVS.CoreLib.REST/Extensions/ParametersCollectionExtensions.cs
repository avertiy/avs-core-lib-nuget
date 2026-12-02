#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using AVS.CoreLib.Abstractions.Rest;
using AVS.CoreLib.Abstractions.Enums;
using AVS.CoreLib.Extensions;
#pragma warning disable CS1591

namespace AVS.CoreLib.REST.Extensions
{
    public static class ParametersCollectionExtensions
    {
        public static bool AddOptional(this IParametersCollection parameters, string key, string? value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            parameters.Add(key, value);
            return true;
        }

        public static bool AddOptional(this IParametersCollection parameters, string key, string? value, params string[] allowedValues)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (!allowedValues.Contains(value))
                throw new ArgumentException($"Invalid parameter value {key}:{value} (allowed values: {string.Join(",", allowedValues)})");

            parameters.Add(key, value);
            return true;
        }

        public static bool AddOptional(this IParametersCollection parameters, string key, int value)
        {
            if (value == 0)
                return false;

            parameters.Add(key, value);
            return true;
        }

        public static void AddRequired(this IParametersCollection parameters, string key, string? value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException($"`{key}` value is mandatory");
            parameters.Add(key, value!);
        }

        public static bool AddOptionalEnum<T>(this IParametersCollection parameters, string key, T value, Func<T, string> converter)
            where T : struct, Enum
        {
            if (value.IsNoneOrUndefined())
                return false;

            var str = converter(value);

            if (string.IsNullOrEmpty(str))
                return false;

            parameters.Add(key, str);
            return true;
        }

        public static bool AddOptionalEnum<T>(this IParametersCollection parameters, string key, T? value, Func<T, string> converter)
            where T : struct, Enum
        {
            if (value == null)
                return false;

            var str = converter(value.Value);

            if (string.IsNullOrEmpty(str))
                return false;

            parameters.Add(key, str);
            return true;
        }

        public static void AddRequired<T>(this IParametersCollection parameters, string key, T value) where T : struct
        {
            if (value.Equals(default))
                throw new ArgumentException($"`{key}` value is mandatory");
            parameters.Add(key, value);
        }

        public static void AddRequired(this IParametersCollection parameters, string key, int value)
        {
            if (value == 0)
                throw new ArgumentException($"`{key}` value is mandatory and must be not 0");
            parameters.Add(key, value);
        }

        public static bool AddOptionalLimit(this IDictionary<string, object> dictionary, string key, int limit, params int[] validValues)
        {
            if (limit == 0)
                return false;

            if (!validValues.Contains(limit))
                throw new ArgumentOutOfRangeException($"Limit `{limit}` must be one of [{string.Join(", ", validValues)}]");

            dictionary.Add(key, limit);
            return true;
        }

        public static bool AddEither(this IParametersCollection parameters, string key1, string? value1, string key2, string? value2)
        {
            if (string.IsNullOrEmpty(value1))
            {
                if (string.IsNullOrEmpty(value2))
                    throw new ArgumentException($"At least one value either `{key1}`, either `{key2}` must be not empty");

                parameters.Add(key2, value2);
                return true;
            }

            parameters.Add(key1, value1);
            return true;
        }
    }
}
#pragma warning restore CS1591