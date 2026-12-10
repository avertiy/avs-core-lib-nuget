#pragma warning disable CS1591
namespace AVS.CoreLib.REST.Authentication
{
    /// <summary>
    /// Resolves <see cref="ApiKeys"/> by given provider and key name e.g. `Binance`, `my-read-key` 
    /// </summary>
    public interface IApiKeysResolver
    {
        ApiKeys GetApiKeys(string provider, string? account, string? name);
    }
}

#pragma warning restore CS1591