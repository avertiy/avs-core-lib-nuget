#nullable enable
using System.Collections.Generic;

namespace AVS.CoreLib.Abstractions.Collections;

/// <summary>
/// Represents a wrapper over <see cref="List{T}"/> collection, helps to merge items, preserving their uniqueness
/// </summary>
public interface IRecordSet<T> : ICollection<T>
{
    /// <summary>
    /// Adds one record to the collection
    /// </summary>
    int AddRecord(T item);

    /// <summary>
    /// Adds portion of fetched records
    /// </summary>
    int AddRecords(IList<T> records);

    /// <summary>
    /// adds unordered records, they will be ordered on the go
    /// </summary>
    int AddUnOrderedRecords(IList<T> items);
    /// <summary>
    /// add ordered records 
    /// </summary>
    int AddOrderedRecords(IList<T> items);

    /// <summary>
    /// gets the record by index
    /// </summary>
    T this[int index] { get; }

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