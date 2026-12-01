#nullable enable
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
namespace AVS.CoreLib.Abstractions.Responses
{
    public interface IRESTApiResponse
    {
        bool Success { get; }
        bool HasData { get; }
        string GetError();
    }

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member