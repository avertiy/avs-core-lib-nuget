using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using AVS.CoreLib.Extensions.Collections;

namespace AVS.CoreLib.Collections;

/// <summary>
/// Multi-value where one key can have multiple values. The values are stored in a list and can be accessed by index.
/// </summary>
[DebuggerDisplay("{ToString()}")]
public sealed class MultiDictionary<TKey, TValue> : BaseDictionary<TKey, IList<TValue>>
    where TKey : notnull
{
    public int TotalCount { get; private set; }

    public MultiDictionary()
    {
    }

    public MultiDictionary(int capacity) : base(capacity) 
    {
    }

    public void Add(TKey key, TValue item)
    {
        TotalCount++;
        if (ContainsKey(key))
        {
            this[key].Add(item);
        }
        else
        {
            this[key] = new List<TValue>() { item };
        }
    }

    /// <summary>
    /// Add item if it's not yet exists in the list,
    /// the <paramref name="predicate"/> determines whether any element in the list by a given key satisfies the condition 
    /// </summary>
    public bool TryAdd(TKey key, TValue item, Func<TValue, bool> predicate)
    {
        if (ContainsKey(key))
        {
            var list = this[key].AsEnumerable();
            if (list.Any(predicate))
                return false;

            this[key].Add(item);
        }
        else
        {
            this[key] = new List<TValue>() { item };
        }

        TotalCount++;
        return true;
    }

    public TValue? FindItem(TKey key, Predicate<TValue> predicate)
    {
        if (!ContainsKey(key))
            return default;

        var list = this[key];
        var index = list.FindIndex(predicate);
        return index == -1 ? default : list[index];
    }

    public bool TryGetItem(TKey key, Predicate<TValue> predicate, out TValue? item)
    {
        item = default;

        if (!ContainsKey(key))
            return false;

        var list = this[key];

        var index = list.FindIndex(predicate);

        if (index == -1)
            return false;

        item = list[index];
        return true;
    }

    public bool TryGetItem(TKey key, out TValue? item, int index = 0)
    {
        item = default;
        if (!ContainsKey(key))
            return false;

        var list = this[key];

        if (list.Count <= index)
            return false;

        item = list[index];
        return true;
    }

    public override bool Remove(TKey key)
    {
        if (Data.TryGetValue(key, out var list))
        {
            TotalCount -= list.Count;
            Data.Remove(key);
            return true;
        }

        return false;
    }

    public override string ToString()
    {
        var sb = new StringBuilder(TotalCount * 10 + 30);
        sb.Append($"MultiDictionary<{typeof(TKey).Name},{typeof(TValue).Name}> ");

        foreach (var kp in Data)
        {
            if (kp.Value.Count > 0)
            {
                sb.Append($"\"{kp.Key}\":[");

                foreach (var value in kp.Value)
                {
                    sb.Append($"{value},");
                }

                sb.Length--;
                sb.Append("] ");
            }
            else
            {
                sb.Append($"{kp.Key}:[] ");
            }
        }

        return sb.ToString();
    }

    public IEnumerable<TValue> GetAllItems()
    {
        foreach(var kp in this)
        {
            foreach (var item in kp.Value)
                yield return item;
        }
    }
}