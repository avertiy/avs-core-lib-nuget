#nullable enable
using System;
using System.Collections.Generic;
using AVS.CoreLib.Abstractions.Enums;

namespace AVS.CoreLib.Abstractions.Collections;

/// <summary>
/// Represents a sorted <see cref="ICollection{T}"/>, allows to add record(s) preserving the <see cref="Sort "/> order
/// </summary>
public interface IRecordSet<T> : ICollection<T>
{
    /// <summary>
    /// Comparer defines how to compare two records to keep the sort order
    /// </summary>
    IComparer<T> Comparer { get; }

    /// <summary>
    /// When <see cref="Comparer"/> returns `0` (records are equal) by default the duplicate is skipped, but the duplicate case could be resolved or logged 
    /// </summary>
    Func<T, T, int>? OnDuplicate { get; }

    /// <summary>
    /// sort order for the records (elements)
    /// </summary>
    Sort Sort { get; }

    /// <summary>
    /// Adds one record to the collection
    /// </summary>
    int AddRecord(T item);

    /// <summary>
    /// Adds batch (portion) of records (you don't know whether records are ordered or no)
    /// </summary>
    int AddRecords(IList<T> records);

    /// <summary>
    /// Adds batch (portion) of unordered records, the records will be added one by one i.e. ordered on the go
    /// </summary>
    int AddUnOrderedRecords(IList<T> items);

    /// <summary>
    /// Adds batch (portion) of ordered records, will throw if records do not follow the <see cref="Sort"/> order
    /// </summary>
    int AddOrderedRecords(IList<T> items);

    /// <summary>
    /// gets the record by index
    /// </summary>
    T this[int index] { get; set; }

    /// <summary>
    /// return index of the record
    /// </summary>
    int IndexOf(T item);

    /// <summary>
    /// Compares two records and returns a value indicating whether one is less than, equal to (duplicate), or greater than the other
    /// <code>
    /// Sort = Desc:
    /// x &lt; y => -1
    /// x eq. y => 0
    /// x > y => 1
    /// 
    /// Sort = Asc:
    /// x > y => -1
    /// x eq. y => 0
    /// x &lt; y => 1
    /// </code>
    /// </summary>
    int Compare(T item, T other);

    /// <summary>
    /// removes record by the given index
    /// </summary>
    /// <param name="index"></param>
    void RemoveAt(int index);

    /// <summary>
    /// Copies elements of the collection to a new array,
    /// returns an array containing the contents of the <see cref="IRecordSet{T}"/>
    /// </summary>
    T[] ToArray();
}