#nullable enable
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

        public static implicit operator APIResponse<T>(T[] data)
        {
            return new APIResponse<T>(data);
        }

        public static implicit operator T[](APIResponse<T> response)
        {
            return response.Data;
        }
    }
}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

