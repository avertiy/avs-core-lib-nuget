#nullable enable
using System;
using System.Collections.Generic;
using AVS.CoreLib.Abstractions.Enums;

namespace AVS.CoreLib.Abstractions.Collections;

/// <summary>
/// Represents a wrapperr (adapter) over <see cref="IRecordSet{T}"/> 
/// provides functionallity to accumulate records when loading paged data, 
/// preserves sort order, auto-drop dulicates when the first record in the next batch is the same as the last one in the prev batch,
/// allows to pre-process records via <see cref="Action"/> delegate, 
/// and filter out records when copying to array or list via <see cref="Filter"/> delegate
/// </summary>
public interface IAccumulator<T> : IEnumerable<T>
{
    /// <summary>
    /// Gets the underlying record set
    /// </summary>
    IRecordSet<T> Records { get; }

    /// <summary>
    /// Gets the sort order
    /// </summary>
    Sort Sort { get; }

    /// <summary>
    /// Use action delegate if records needs to be pre-processed
    /// </summary>
    Action<T>? Action { get; set; }

    /// <summary>
    /// Output filter delegate: the inner <see cref="IRecordSet{T}"/> collection will contain all records (except duplicates)
    /// but when doing <see cref="ToArray"/> or <see cref="ToList"/> output filter will be applied
    /// </summary>
    Func<T, bool>? Filter { get; set; }

    /// <summary>
    /// Adds one record to the collection
    /// </summary>
    int AddRecord(T record);

    /// <summary>
    /// Adds batch (portion) of records (ordered or unordered, the accumulator will handle it) 
    /// </summary>
    int AddRecords(IList<T> records);

    /// <summary>
    /// Adds batch (portion) of ordered records
    /// </summary>
    int AddOrderedRecords(IList<T> records);

    /// <summary>
    /// Returns Count of records in the collection
    /// </summary>
    int Count { get; }
    /// <summary>
    /// Returns record by a given index
    /// </summary>
    T this[int index] { get; set; }

    /// <summary>
    /// Copies elements of the inner <see cref="IRecordSet{T}"/> collection to a new array, appying the <see cref="Filter"/> if defined
    /// </summary>
    T[] ToArray();
    /// <summary>
    /// Copies elements of the inner <see cref="IRecordSet{T}"/> collection to a new list, appying the <see cref="Filter"/> if defined
    /// </summary>
    List<T> ToList();
}