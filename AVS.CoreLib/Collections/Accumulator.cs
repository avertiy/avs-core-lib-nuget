using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AVS.CoreLib.Abstractions.Collections;
using AVS.CoreLib.Abstractions.Enums;

namespace AVS.CoreLib.Collections;

public class Accumulator<T> : IAccumulator<T>
{
    public RecordSet<T> Records { get; }

    public Sort Sort
    {
        get => Records.Sort; 
        set => Records.Sort = value;
    }

    public Func<T, bool>? Filter { get; set; }

    public Accumulator(int capacity, IComparer<T> comparer)
    {
        Records = new RecordSet<T>(capacity, comparer)
        {
            OnDuplicate = HandleDuplicate
        };
    }

    protected virtual int HandleDuplicate(T item, T other)
    {
        // do nothing, i.e. it's OK to omit the duplicate
        return 0;
    }

    public T this[int index]
    {
        get => Records[index];
        set => Records[index] = value;
    }

    public void Add(T item)
    {
        if (Filter != null && Filter.Invoke(item) == false)
            return;

        Records.Add(item);
    }

    /// <summary>
    /// Adds range of records,
    /// if records are unordered they will be ordered on the go <see cref="RecordSet{T}.AddUnOrderedRecords(IList{T})"/>
    /// </summary>
    public int AddRecords(IList<T> records)
    {
        if (Filter != null)
        {
            var filtered = records.Where(x => Filter.Invoke(x)).ToArray();
            return Records.AddRecords(records);
        }

        return Records.AddRecords(records);
    }

    /// <summary>
    /// Adds range of records,
    /// records must be sorted (<see cref="RecordSet{T}.Sort"/>), will throw an exception if records are unordered
    /// </summary>
    public int AddOrderedRecords(IList<T> records)
    {
        return Records.AddOrderedRecords(records);
    }

    public List<T> ToList()
    {
        var records = Filter == null
            ? Records.ToList()
            : Records.Where(Filter).ToList();

        return records;
    }

    public int Count => Records.Count;

    public IEnumerator<T> GetEnumerator()
    {
        return Records.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public T[] ToArray()
    {
        var records = Filter == null
            ? Records.ToArray()
            : Records.Where(Filter).ToArray();
        return records;
    }
}