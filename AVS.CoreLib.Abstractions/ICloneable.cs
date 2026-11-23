using System;

namespace AVS.CoreLib.Abstractions
{
    /// <summary>
    /// Provides a generic contract for creating a copy of an existing object instance via <see cref="Clone"/> method
    /// </summary>
    public interface ICloneable<out T>
    {
        /// <summary>
        /// Create copy of 
        /// </summary>
        T Clone();
    }

    /// <summary>
    /// Provides a generic contract for mapping to T object via <see cref="Map"/> method
    /// </summary>
    public interface IMapableTo<T>
    {
        /// <summary>
        /// Map source object to <typeparamref name="T"/> object
        /// </summary>
        T Map();
    }
}