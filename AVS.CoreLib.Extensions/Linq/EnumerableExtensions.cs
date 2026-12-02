using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AVS.CoreLib.Extensions.Collections;
using AVS.CoreLib.Abstractions.Enums;
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
namespace AVS.CoreLib.Extensions.Linq
{
    /*
     !!!!!!!!!!!!!!!!!!  ATTENTION !!!!!!!!!!!!!!!!!
     the yield operator is crucial in Enumerable extensions, because it allows to process records in one pass (loop) when we have a chain of extensions 
     e.g. source.Skip(10).Where(...).Process(...).ToArray() - the yield operator allows to process records in one pass
     while foreach loop without yield operator will process records in multiple passes (loops), which may lead to an issues
     */

    public static class EnumerableExtensions
    {
        public static void ForEach<T>(this IEnumerable<T> items, Action<T> action)
        {
            foreach (var item in items)
                action(item);
        }

        public static IEnumerable<T> Process<T>(this IEnumerable<T> source, Action<T> action)
        {
            foreach (var item in source)
            {
                action.Invoke(item);
                yield return item;
            }
        }

        public static IEnumerable<TResult> Cast<T, TResult>(this IEnumerable<T> source)
        {
            return new CastIterator<T, TResult>(source);
        }

        public static IEnumerable<TResult> Cast<TResult>(this IEnumerable source, Func<object, TResult> cast)
        {
            return new CastIterator<TResult>(source, cast);
        }

        public static IEnumerable<TResult> ConvertAll<T, TResult>(this IEnumerable<T> items, Func<T, TResult> func)
        {
            foreach (var item in items)
            {
                yield return func(item);
            }
        }

        public static IEnumerable<T> OrderBy<T, Key>(this IEnumerable<T> source, Func<T, Key> selector, Sort direction)
        {
            if (direction == Sort.None)
                return source;

            return direction == Sort.Asc ? source.OrderBy(selector) : source.OrderByDescending(selector);
        }

        //sometimes VS can't resolve a namespace, try to typing OrderBy2(..) it will help to resolve the namespace
        public static IEnumerable<T> OrderBy2<T, Key>(this IEnumerable<T> source, Func<T, Key> selector, Sort direction)
        {
            if (direction == Sort.None)
                return source;

            return direction == Sort.Asc ? source.OrderBy(selector) : source.OrderByDescending(selector);
        }

        public static IOrderedEnumerable<T> ThenBy<T, Key>(this IOrderedEnumerable<T> source, Func<T, Key> selector, Sort direction)
        {
            if (direction == Sort.None)
                return source;

            return direction == Sort.Asc ? source.ThenBy(selector) : source.ThenByDescending(selector);
        }

        public static IEnumerable<T> Limit<T>(this IEnumerable<T> source, int limit)
        {
            return limit > 0 ? source.Take(limit) : source;
        }

        public static IEnumerable<T> ExceptBy<T, TKey>(this IEnumerable<T> source, HashSet<TKey> keys, Func<T, TKey> keySelector)
        {
            return source.Where(x => !keys.Contains(keySelector(x)));
        }

        public static IEnumerable<T> ExceptBy<T, TKey>(this IEnumerable<T> source, IEnumerable<T> other, Func<T, TKey> keySelector)
        {
            var otherKeys = new HashSet<TKey>(other.Select(keySelector));
            return source.Where(x => !otherKeys.Contains(keySelector(x)));
        }
    }

    public static class EnumerableSpecialExtensions

    {
        public static int Count(this IEnumerable col)
        {
            var counter = 0;

            foreach (var item in col)
                counter++;

            return counter;
        }

        public static bool IsAscending<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, int count = 0) where TKey : IComparable<TKey>
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            using var enumerator = source.GetEnumerator();

            if (!enumerator.MoveNext())
                return true; // An empty sequence is considered ascending.

            var previous = selector(enumerator.Current);

            while (enumerator.MoveNext())
            {
                var current = selector(enumerator.Current);

                if (current.CompareTo(previous) < 0)
                    return false;

                previous = current;
                count--;
                if (count == 0)
                    break;
            }

            return true;
        }

        public static bool IsDescending<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, int count = 0) where TKey : IComparable<TKey>
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            using var enumerator = source.GetEnumerator();

            if (!enumerator.MoveNext())
                return true; // An empty sequence is considered descending.

            var previous = selector(enumerator.Current);

            while (enumerator.MoveNext())
            {
                var current = selector(enumerator.Current);

                if (previous.CompareTo(current) < 0)
                    return false;

                previous = current;

                count--;
                if (count == 0)
                    break;
            }

            return true;
        }

        /// <summary>
        /// The method returns overlapping windows, which is perfect for analysis, moving averages, etc.
        /// <code>
        ///  [1, 2, 3, 4, 5].SlidingWindow(3); => [1,2,3], [2, 3, 4], [3, 4, 5]
        /// </code>
        /// </summary>
        public static IEnumerable<T[]> SlidingWindow<T>(this IEnumerable<T> source, int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize));

            var queue = new Queue<T>(windowSize);

            foreach (var item in source)
            {
                queue.Enqueue(item);

                if (queue.Count == windowSize)
                {
                    yield return queue.ToArray();
                    queue.Dequeue();
                }
            }
        }
    }
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member