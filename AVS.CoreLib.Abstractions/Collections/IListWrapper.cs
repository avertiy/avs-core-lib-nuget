using System.Collections.Generic;

namespace AVS.CoreLib.Abstractions.Collections
{
    /// <summary>
    /// Implementing <see cref="ICollection{T}"/> is a bit too much
    /// when we only need to expose basic Add(T item ) method
    /// </summary>
    public interface IListWrapper<in T>
    {
        void Add(T item);
    }
}