using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

#nullable enable

namespace top.kuriko.Common
{
    public record EqualityComparerWrapper<T>(Func<T, T, bool> EqualsFunc, Func<T, int>? GetHashCodeFunc) : IEqualityComparer<T>
    {
        public EqualityComparerWrapper(Func<T, T, bool> equals) : this(equals, null) { }
        bool IEqualityComparer<T>.Equals(T x, T y) => EqualsFunc(x, y);
        int IEqualityComparer<T>.GetHashCode(T obj) => GetHashCodeFunc?.Invoke(obj) ?? 0;
    }
}

#nullable restore
