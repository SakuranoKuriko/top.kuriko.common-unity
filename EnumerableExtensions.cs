using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable

namespace top.kuriko.Common
{
    public static class EnumerableExtensions
    {
        public static IEnumerable<T> Distinct<T>(this IEnumerable<T> source, Func<T, T, bool> equals)
            => source.Distinct(new EqualityComparerWrapper<T>(equals));
        public static IEnumerable<T> Distinct<T>(this IEnumerable<T> source, Func<T, T, bool> equals, Func<T, int> getHashCode)
            => source.Distinct(new EqualityComparerWrapper<T>(equals, getHashCode));
        public static IEnumerable<T> DistinctBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
            => source.Distinct(new EqualityComparerWrapper<T>(
                (x, y) => Comparer<TKey>.Default.Compare(keySelector(x), keySelector(y)) == 0,
                obj => HashCode.Combine(keySelector(obj))
                ));

        public static int IndexOf<T>(this IEnumerable<T> source, T item)
        => source.IndexOf(item, (x, y) => Comparer<T>.Default.Compare(x, y) == 0);
        public static int IndexOf<T>(this IEnumerable<T> source, T item, Func<T, T, bool> equals)
        {
            var index = 0;
            foreach (var x in source)
            {
                if (equals(x, item))
                    return index;
                index++;
            }
            return -1;
        }

        public static List<List<T>> Cartesian<T>(this IReadOnlyList<IReadOnlyList<T>> source)
        {
            if (source.Count == 0)
                return new();
            var list = Enumerable.Repeat(0, source.Select(x => x.Count).Aggregate((x, y) => x * y))
                .Select(_ => new List<T>())
                .ToList();
            for (var i = 0; i < source.Count; i++)
            {
                var x = source[i];
                for (var j = 0; j < x.Count; j++)
                    list[i * x.Count + j].Add(x[j]);
            }
            return list;
        }

        public static T FuzzyBinarySearch<T>(this IReadOnlyList<T> values, T target) where T : IComparable<T>
        => FuzzyBinarySearch(values, target, Comparer<T>.Default.Compare);
        
        public static T FuzzyBinarySearch<T>(this IReadOnlyList<T> values, T target, IComparer<T> comparer)
        => FuzzyBinarySearch(values, target, comparer.Compare);

        public static T FuzzyBinarySearch<T>(this IReadOnlyList<T> values, T target, Func<T, T, int> compare)
        {
            if (values.Count == 0)
                throw new IndexOutOfRangeException();
            var lo = 0;
            var hi = values.Count - 1;
            while (true)
            {
                if (lo == hi)
                    return values[lo];
                if (hi - lo == 1)
                {
                    var lv = compare(target, values[lo]);
                    if (lv < 0)
                        return values[lo];
                    var hv = compare(target, values[hi]);
                    if (hv > 0)
                        return values[hi];
                    if (Math.Abs(lv) > Math.Abs(hv))
                        return values[hi];
                    return values[lo];
                }
                var i = (hi - lo) / 2;
                var r = compare(target, values[i]);
                if (r == 0)
                    return values[i];
                else if (r < 0)
                    hi = i;
                else lo = i;
            }
        }
    }
}

#nullable restore
