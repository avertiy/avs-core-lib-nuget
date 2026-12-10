#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AVS.CoreLib.Abstractions.Responses;
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
namespace AVS.CoreLib.REST.Responses
{
    public class APIResponse<T> : IRESTApiResponse
    {
        private T[]? _data;
        public T[] Data => _data ?? [];
        public bool HasData => _data != null && _data.Length > 0;

        public bool Success => _data != null;

        public APIResponse(T[]? data) { _data = data; }
        public APIResponse() { }

        public string GetError()
        {
            return string.Empty;
        }

        public static implicit operator APIResponse<T>(T[]? data)
        {
            return new APIResponse<T>(data);
        }

        public static implicit operator T[](APIResponse<T> response)
        {
            return response.Data;
        }
    }

    /// <summary>
    /// Keyed API Response helps to handle json response in either keyed dictionary format, either in json array
    /// (simplified keyed format when there is only 1 key in response) 
    /// <code>
    /// // 1. keyed response
    /// { 
    ///     "key1":[..],
    ///     "key2":[..]
    /// }
    /// // 2. array response
    ///     [..] // simplified response format omits the key due to it's known by caller 
    /// </code>
    /// </summary>
    public class KeyedAPIResponse<T> : IRESTApiResponse
    {
        private Dictionary<string, T[]>? _data = null!;
        public bool HasData => _data != null && _data.Count > 0;
        public bool Success => _data != null;
        public string[] Keys => _data?.Keys.ToArray() ?? [];
        public int Count => _data != null ? _data.Count : 0;
        public Dictionary<string, T[]> Data => _data ?? new(0);

        public KeyedAPIResponse() { _data = new (0); }
        public KeyedAPIResponse(Dictionary<string, T[]>? data) { _data = data; }
        public KeyedAPIResponse(T[]? data) {
            _data = new Dictionary<string, T[]>(1);
            if (data != null)
                _data.Add(string.Empty, data);
        }

        public string GetError()
        {
            return string.Empty;
        }

        public TResult[] Map<TResult>(Func<string, T[], TResult[]> map)
        {
            var list = new List<TResult>();

            foreach (var kv in Data)
            {
                var items = map.Invoke(kv.Key, kv.Value);
                list.AddRange(items);
            }

            return list.ToArray();
        }
    }
}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

