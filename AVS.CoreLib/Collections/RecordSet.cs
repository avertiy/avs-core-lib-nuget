using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AVS.CoreLib.Abstractions.Collections;
using AVS.CoreLib.Extensions;
using AVS.CoreLib.Extensions.Collections;
using AVS.CoreLib.Abstractions.Enums;
using AVS.CoreLib.Guards;
using AVS.CoreLib.Extensions.Linq;

namespace AVS.CoreLib.Collections
{
    /// <summary>
    /// Represents a wrapper over <see cref="List{T}"/> collection,
    /// helps to merge items, preserving their uniqueness and ascending/descending sort order
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
    public class RecordSet<T> : IRecordSet<T>
    {
        /// <summary>
        /// Compare records e.g. by Timestamp, in most fetch data cases when timestamp is equal, it means a duplicate record
        /// by default duplicates are skiiped, you can also resolve collision via <see cref="OnDuplicate"/>
        /// </summary>
        public IComparer<T> Comparer { get; }
        public List<T> Records { get; }

        public Action<T>? Action { get; set; }
        public Func<T, T, int>? OnDuplicate { get; set; }
        
        public Sort Sort { get; set; } = Sort.Desc;
        public int Count => Records.Count;
        public bool IsReadOnly => false;

        public RecordSet(int capacity, IComparer<T> comparer)
        {
            Comparer = comparer;
            Records = new List<T>(capacity);
        }

        public T this[int index]
        {
            get => Records[index];
            set => Records[index] = value;
        }

        public void Add(T record)
        {
            AddRecord(record);
        }

        public int AddRecord(T record)
        {
            if (Records.Count == 0)
            {
                Action?.Invoke(record);
                Records.Add(record);
                return 1;
            }

            var compare = Compare(record, Records[^1]);

            if (compare < 0)
            {
                Action?.Invoke(record);
                Records.Add(record);
                return 1;
            }

            if (compare == 0)
                return 0;

            var ind = FindIndexToInsert(record);

            if (ind > -1)
            {
                Action?.Invoke(record);
                Records.Insert(ind, record);
                return 1;
            }

            return 0;
        }

        public int AddRecords(IList<T> records)
        {
            var n = records.Count < 5 ? records.Count : 5;
            var sort = records.GetSortOrder(Comparer, n);
            return sort == Sort
                ? AddOrderedRecords(records)
                : AddUnOrderedRecords(records);
        }

        /// <summary>
        /// records must to be ordered, if not the exception will be thrown
        /// </summary>
        public int AddOrderedRecords(IList<T> records)
        {
            if (records.IsNullOrEmpty())
                return 0;

            Records.EnsureCapacity(Records.Count + records.Count);

            if (records.Count == 1)
                return AddRecord(records[0]);

            // optimistic assumption: quick check sort order on few items
            var n = Math.Min(10, records.Count);
            var offset = records.Count - n; 
            Guard.Array.MustBeSorted(records, Sort, Comparer, n, offset);

            if (Records.Count == 0)
            {
                return AddRange(records);
            }

            int compare = Compare(records[0], Records[^1]);

            if (compare < 0)
            {
                return AddRange(records);
            }

            compare = Compare(records[^1], Records[^1]);

            if (compare < 0)
            {
                // "older items" I mean records compared by Timestamp property but it could be other property like Price in this case it's chepest items
                var olderItems = records.Skip(1).Where(x => Compare(x, Records[^1]) < 0);
                return AddRange(olderItems);
            }

            compare = Compare(records[0], Records[0]);

            if (compare > 0)
            {
                var newestItems = records.Where(x => Compare(x, Records[0]) > 0).ToArray();
                Records.InsertRange(newestItems);
                return newestItems.Length;
            }

            return 0;
        }

        /// <summary>
        /// items will be ordered on the go 
        /// </summary>
        public int AddUnOrderedRecords(IList<T> items)
        {
            if (items.IsNullOrEmpty())
                return 0;

            Records.EnsureCapacity(Records.Count + items.Count);

            if (items.Count == 1)
                return AddRecord(items[0]);

            var counter = 0;
            var i = 0;

            if (Records.Count == 0)
            {
                Records.Add(items[i]);
                counter++;
                i++;
            }

            var last = Records[^1];

            for(;i < items.Count; i++)
            {
                var item = items[i];
                var compare = Compare(item, last);

                // skip if duplicate
                if (compare == 0)
                    continue;

                if (compare < 0)
                {
                    Records.Add(item);
                    counter++;
                    last = item;
                    continue;
                }

                var ind = FindIndexToInsert(item);
                if (ind > -1)
                {
                    Records.Insert(ind, item);
                    counter++;
                    continue;
                }
            }

            return counter;
        }

        /// <summary>
        /// Compares two records and returns a value indicating whether one is less than, equal to (duplicate), or greater than the other
        /// when <see cref="Sort"/> is Asc the return compare result is flipped.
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
        public int Compare(T x, T y)
        {
            var compare = Comparer.Compare(x, y);

            if (compare == 0)
                compare = OnDuplicate?.Invoke(x, y) ?? 0;

            if (compare == 0)
                return 0;

            return Sort == Sort.Desc ? compare : -compare;
        }

        public IEnumerator<T> GetEnumerator() => Records.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public int IndexOf(T item) => Records.IndexOf(item);

        public void RemoveAt(int index)
        {
            Records.RemoveAt(index);
        }

        public bool Remove(T item) => Records.Remove(item);

        public void Clear()
        {
            Records.Clear();
        }

        public bool Contains(T item) => Records.Contains(item);

        public void CopyTo(T[] array, int arrayIndex)
        {
            Records.CopyTo(array, arrayIndex);
        }

        public T[] ToArray() => Records.ToArray();

        public override string ToString()
        {
            var str = $"RecordSet<{typeof(T).Name}> #{Count}";
            if (Records.Count == 0)
                return str;

            var arrStr = Records.Count < 10
                ? string.Join(",", Records)
                : string.Join(",", Records.Take(10)) + "..";
            return $"{str} [{arrStr}]";
        }


        private int AddRange(IEnumerable<T> records)
        {
            var initialCount = Records.Count;

            if (Action != null)
                Records.AddRange(records.Process(Action));
            else 
                Records.AddRange(records);

            return Records.Count - initialCount;
        }

        private int FindIndexToInsert(T item)
        {
            if (Records.Count == 1)
                return 0;

            int left = 0;
            int right = Records.Count - 1;

            while (left <= right)
            {
                // Avoids potential integer overflow compared to (left + right) / 2
                int mid = left + (right - left) / 2;
                int compare = Compare(item, Records[mid]);

                if (compare == 0)
                {
                    return -1; // Duplicate found
                }

                // Since Records is sorted DESC:
                if (compare > 0)
                {
                    // item is GREATER than Records[mid], so it belongs to the LEFT
                    right = mid - 1;
                }
                else
                {
                    // item is LESS than Records[mid], so it belongs to the RIGHT
                    left = mid + 1;
                }
            }

            // If we didn't find a duplicate, 'left' is the exact insertion index.
            // (Optional) If your caller handles appending separately and expects -1 when 
            // the item is smaller than everything in the list, keep this check:
            var ind = left < Records.Count ? left : -1;

            //var ind2 = FullScan(0, Records.Count);

            //if (ind != ind2)
            //{
            //    return ind2;
            //}

            return ind;

            //int FullScan(int fromIndex, int count)
            //{
            //    //[10,6,5] find index for `8`      
            //    // initial: Compare(8,5) => 1 can't append `8`, need to FindIndex where to insert it
            //    // [0]: Compare(8,10) => -1
            //    // [1]: Compare(8, 6) => 1
            //    // answer: index = 1
            //    for (var i = fromIndex; i < count; i++)
            //    {
            //        var compare = Compare(item, Records[i]);

            //        if (compare == 0)
            //            break;

            //        if (compare > 0)
            //            return i;
            //    }

            //    return -1;
            //}
        }
    }
}
