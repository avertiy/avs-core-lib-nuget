#nullable enable
using System;
using System.Collections.Generic;
using AVS.CoreLib.Abstractions.Enums;

namespace AVS.CoreLib.Abstractions.Collections;

/// <summary>
/// Accumulator is an adapter to <see cref="IRecordSet{T}"/> 
/// provides functionallity to accumulate records when loading paged data, 
/// (i) preserves sort order
/// (ii) drops duplicates when the first record in the batch is the duplicate of the last one in the prev batch,
/// (iii) allows to pre-process records via <see cref="Action"/> delegate, 
/// (iv) allows to filter records via <see cref="Filter"/> delegate
/// (NOTE output filter is applied when copying data to array or to list, not when adding records to the inner <see cref="IRecordSet{T}"/> collection) 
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