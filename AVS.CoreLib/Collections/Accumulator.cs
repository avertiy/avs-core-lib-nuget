using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AVS.CoreLib.Abstractions.Collections;
using AVS.CoreLib.Abstractions.Enums;
using AVS.CoreLib.Extensions.Linq;

namespace AVS.CoreLib.Collections;

public class Accumulator<T> : IAccumulator<T>
{
    public IRecordSet<T> Records { get; init; }
    public Sort Sort => Records.Sort;

    public Action<T>? Action { get; set; }
    /// <summary>
    /// Output filter i.e. all records except duplicates will be added to the record set, but when 
    /// </summary>
    public Func<T, bool>? Filter { get; set; }

    public Accumulator(int capacity, IComparer<T> comparer, Sort sort = Sort.Desc)
    {
        Records = new RecordSet<T>(capacity, comparer)
        {
            Sort = sort,
            OnDuplicate = HandleDuplicate,
        };
    }

    public Accumulator(IRecordSet<T> records)
    {
        Records = records;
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

    public int AddRecord(T item)
    {
        // pre-process
        Action?.Invoke(item);

        return Records.AddRecord(item);
    }

    /// <summary>
    /// Adds range of records,
    /// if records are unordered they will be ordered on the go <see cref="RecordSet{T}.AddUnOrderedRecords(IList{T})"/>
    /// </summary>
    public int AddRecords(IList<T> records)
    {
        var data = records;

        if (Action != null)
            data.ForEach(x => Action.Invoke(x));

        return Records.AddRecords(data);
    }

    /// <summary>
    /// Adds range of records,
    /// records must be sorted (<see cref="RecordSet{T}.Sort"/>), will throw an exception if records are unordered
    /// </summary>
    public int AddOrderedRecords(IList<T> records)
    {
        var data = records;

        if (Action != null)
            data.ForEach(x => Action.Invoke(x));

        return Records.AddOrderedRecords(data);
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

    public List<T> ToList()
    {
        var records = Filter == null
            ? Records.ToList()
            : Records.Where(Filter).ToList();

        return records;
    }
}