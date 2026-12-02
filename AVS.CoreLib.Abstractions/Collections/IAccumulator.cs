#nullable enable
using System;
using System.Collections.Generic;

namespace AVS.CoreLib.Abstractions.Collections;

/// <summary>
/// Represents a wrapper over <see cref="IRecordSet{T}"/> collection, 
/// helps to accumualte, pre-process and/or filter fetched data,
/// preserving sort order and uniqueness
/// </summary>
public interface IAccumulator<T> : IEnumerable<T>, IListWrapper<T>
{
    /// <summary>
    /// Use action if record needs to be pre-processed before adding to the collection
    /// </summary>
    //Action<T>? Action { get; set; }
    Func<T, bool>? Filter { get; set; }
    int AddRecords(IList<T> records);
    int Count { get; }
    T this[int index] { get; set; }
}