using System;
using System.Collections.Generic;
using AVS.CoreLib.Abstractions.Enums;
using AVS.CoreLib.Guards;

namespace AVS.CoreLib.Extensions.Collections
{
    /// <summary>
    /// Provides various extension methods to array functionality
    /// </summary>
    public static class ArrayExtensions
    {
        /// <summary>
        /// test given source collection whther it is ordered or not, returns sort order 
        /// </summary>
        /// <returns>asc/desc - when items respectively ordered, none - when not ordered</returns>
        public static Sort GetSortOrder<T>(this IList<T> source, IComparer<T> comparer, int count = 0)
        {
            var n = source.Count <= 2 || count + 1 > source.Count
                ? source.Count
                : count + 1;

            var sort = Sort.None;

            for (var i = 0; i < n - 1; i++)
            {
                var compareResult = comparer.Compare(source[i], source[i + 1]);

                if (compareResult == 0)
                {
                    // do more iterations if sort is undefined yet
                    if (sort == Sort.None && i + 2 < source.Count)
                        n++;
                    continue;
                }

                if (sort == Sort.None)
                {
                    sort = compareResult < 0 ? Sort.Asc : Sort.Desc;
                    continue;
                }

                if (compareResult < 0 && sort == Sort.Asc || compareResult > 0 && sort == Sort.Desc)
                    continue;

                sort = Sort.None;
                break;
            }

            return sort;
        }

        /// <summary>
        /// test source collection whether it is sorted in ascedning order
        /// </summary>
        public static bool IsSortedAsc<T>(this IList<T> source, IComparer<T> comparer, int count = 0, int offset = 0)
        {
            var startIndex = offset >= 0 && offset < source.Count - 3 ? offset : 0;
            var remaining = source.Count - startIndex;
            var take = count == 0 ? remaining : Math.Min(count, remaining);
            var endIndex = offset + take - 1;

            for (var i = startIndex; i < endIndex; i++)
            {
                if (comparer.Compare(source[i], source[i + 1]) > 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// test source collection whether it is sorted in descedning order
        /// </summary>
        public static bool IsSortedDesc<T>(this IList<T> source, IComparer<T> comparer, int count = 0, int offset = 0)
        {
            var startIndex = offset >= 0 && offset < source.Count - 3 ? offset : 0;
            var remaining = source.Count - startIndex;
            var take = count == 0 ? remaining : Math.Min(count, remaining);
            var endIndex = offset + take - 1;

            for (var i = startIndex; i < endIndex; i++)
            {
                if (comparer.Compare(source[i], source[i + 1]) < 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Inserts an element into a sorted array while maintaining the sorted order. If the element already exists in the array, it will be omitted.
        /// </summary>
        /// <returns>returns true if the element was inserted, false otherwise</returns>
        public static bool InsertSorted<T>(this T[] elements, T element) where T : IComparable<T>
        {
            for (int i = 0; i < elements.Length; i++)
            {
                var compareResult = elements[i].CompareTo(element);

                // 1. Duplicate found
                if (compareResult == 0) // elements[i] == item
                    return false;

                // 2. We found where the new element fits
                if (compareResult > 0) // elements[i] > item
                {
                    // Shift everything from 'i' to the right by 1
                    // (Since max length is 10, Array.Copy or a mini loop is extremely cheap)
                    Array.Copy(elements, i, elements, i + 1, elements.Length - i - 1);
                    elements[i] = element;
                    return true;
                }

                // 3. Reached the end
                if (EqualityComparer<T>.Default.Equals(elements[i], default(T)))
                {
                    elements[i] = element;
                    return true;
                }
            }

            return false; // Array is full
        }

        /// <summary>
        /// Converts the array to a string representation.
        /// </summary>
        public static string AsString<T>(this T[] arr, string separator = ",", bool wrapInBrackets = true)
        {
            return wrapInBrackets
                ? $"[{string.Join(separator, arr)}]"
                : string.Join(separator, arr);
        }
    }
}